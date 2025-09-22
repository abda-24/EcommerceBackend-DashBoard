using Shared.BusketDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IBusketService
    {
        //Create Or Update Busket
        Task<BasketDto> GetBusketAsync(string key);
        Task<BasketDto> CreateOrUpdateBusket(BasketDto basket);
        Task<bool> DeleteBusketAsync(string key);

    }
}
