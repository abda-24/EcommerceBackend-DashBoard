using AutoMapper;
using DomainLayer.Models.BusketModule;
using Shared.BusketDto;

namespace Services.Mapping
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BusketItem, BasketItemDto>().ReverseMap();
        }
    }
}
