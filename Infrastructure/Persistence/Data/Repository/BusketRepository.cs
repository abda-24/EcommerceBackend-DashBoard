using DomainLayer.Contracts;
using DomainLayer.Models.BusketModule;
using StackExchange.Redis;
using System.Text.Json;

namespace Persistence.Data.Repository
{
    public class BusketRepository(IConnectionMultiplexer _connection) : IBusketRepository
    {
        private readonly IDatabase _database = _connection.GetDatabase();

        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TimeToLive = null)
        {
            if (basket == null)
                return null;

            // Serialize basket object
            var busketJson = JsonSerializer.Serialize(basket);

            // تخزين الباسكت في Redis
            var createdOrUpdated = await _database.StringSetAsync(
                basket.Id.ToString(), 
                busketJson,
                TimeToLive ?? TimeSpan.FromDays(30) 
            );

            if (!createdOrUpdated)
                return null; 

         
            return await GetBasketAsync(basket.Id.ToString());
        }

        public async Task<bool> DeleteBasketAsync(string Id)
            => await _database.KeyDeleteAsync(Id);

        public async Task<CustomerBasket?> GetBasketAsync(string Key)
        {
            var busket = await _database.StringGetAsync(Key);

            if (busket.IsNullOrEmpty)
                return null;

            return JsonSerializer.Deserialize<CustomerBasket>(busket);
        }
    }
}
