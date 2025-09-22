using DomainLayer.Models.BusketModule;

namespace DomainLayer.Contracts
{
    public interface IBusketRepository
    {
        Task<CustomerBasket?> GetBasketAsync(string Key);
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TimeToLive = null);
        Task<bool> DeleteBasketAsync(string Id);

    }
}
