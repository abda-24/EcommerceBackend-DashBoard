using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.BusketDto;

namespace Presentation
{
    
    public class BasketController(IServiceManger _serviceManger):BaseController
    {
        //Get Baskt
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket(string key)
        {
            var basket = await _serviceManger.BusketService.GetBusketAsync(key);
            return Ok(basket);
        }

        //Creat Or Update 

        // Create Or Update
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket([FromBody] BasketDto basket)
        {
            var result = await _serviceManger.BusketService.CreateOrUpdateBusket(basket);
            return Ok(result);
        }


        //Delete Basket

        [HttpDelete("{key}")]
        public async Task<ActionResult<bool>> DeleteBasket(string key)
        {
           var basket = await _serviceManger.BusketService.DeleteBusketAsync(key);
            return Ok(basket);
        }

        


    }
}
