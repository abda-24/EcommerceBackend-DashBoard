using DomainLayer.Contracts;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace Persistence.Data.Repository
{
    public class CachRepository (IConnectionMultiplexer connection): ICacheRepository
    {
        readonly IDatabase _databas = connection.GetDatabase();
        public async Task<string> GetAsync(string Cachekey)
        {
           var CachValue = await _databas.StringGetAsync(Cachekey);
            return CachValue.IsNullOrEmpty ? null : CachValue.ToString();
          ;
        }

        public async Task SetAsync(string Cachekey, string Cachevalue, TimeSpan TimeToLive)
        {
          await   _databas.StringSetAsync(Cachekey, Cachevalue, TimeToLive);
        }
    }
}
