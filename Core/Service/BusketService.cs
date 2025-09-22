using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.BusketModule;
using ServicesAbstraction;
using Shared.BusketDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BusketService(IBusketRepository _busketRepository,IMapper _mapper) : IBusketService
    {
        public async Task<BasketDto> CreateOrUpdateBusket(BasketDto basket)
        {
            var CustomerBasket = _mapper.Map<BasketDto,CustomerBasket>(basket);
            var CreatBasket = _busketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            if (CustomerBasket is not null)
                return await GetBusketAsync(basket.Id);
            else
                throw new Exception ("Cannot update basket now, please try again later.");

        }




        public async Task<BasketDto> GetBusketAsync(string key)
        {
           var Busket = await _busketRepository.GetBasketAsync(key);
            if (Busket is not null)
               return  _mapper.Map<CustomerBasket, BasketDto>(Busket);
            else
                 throw new BasketNotFoundException(key);
        }


        public async Task<bool> DeleteBusketAsync(string key) => await _busketRepository.DeleteBasketAsync(key);

    }
}
