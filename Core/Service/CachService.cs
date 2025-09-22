using DomainLayer.Contracts;
using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services
{
    public class CachService(ICacheRepository cacheRepository) : ICachService
    {
        public async Task<string?> GetCachKey(string Cachkey)=> await cacheRepository.GetAsync(Cachkey);
        

        public Task SetCachKey(string Cachkey, object CachValue, TimeSpan timetolive)
        {
           var value = JsonSerializer.Serialize(CachValue);
           return  cacheRepository.SetAsync(Cachkey, value, timetolive);

        }
    }
}
