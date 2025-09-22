using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface ICachService
    {
        Task<string?>GetCachKey(string Cachkey);
        Task SetCachKey (string Cachkey,object CachValue,TimeSpan timetolive);
    }
}
