using AutoMapper;
using DomainLayer.Models.OrderModule;
using Shared.IdentityDtos;
using Shared.OrderDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Mapping
{
    public class OrderProfile:Profile
    {
        
            public OrderProfile()
            {
                CreateMap<AddressDto, OrderAddress>().ReverseMap();

                CreateMap<Order, OrderToReturnDto>()
                    .ForMember(D => D.deliveryMethod, O => O.MapFrom(S => S.deliveryMethod.ShortName))
                    .ForMember(D => D.address, O => O.MapFrom(S => S.orderAddress)) // ✅ ده أهم سطر
                    .ForMember(D => D.total, O => O.MapFrom(S => S.GetTotal()));

                CreateMap<OrderItem, OrderItemDto>()
                    .ForMember(D => D.productName, O => O.MapFrom(D => D.Product.ProductName))
                    .ForMember(D => D.pictureUrl, O => O.MapFrom<OrderItemPictureResolver>());
            CreateMap<DeliveryMethod, DeliveryMethodDto>();
            }
        }

    }

