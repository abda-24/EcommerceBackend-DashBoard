using AutoMapper;
using DomainLayer.Models.ProductModule;
using Services.Mapping;
using Shared.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Mapping
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dist => dist.BrandName, options => options.MapFrom(Src => Src.ProductBrand.Name))
                .ForMember(dist => dist.TypeName, options => options.MapFrom(Src => Src.ProductType.Name))
           .ForMember(dest => dest.ImageUrl  , opt => opt.MapFrom<PictureUrlResolver>());

            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType,TypeDto>();

        }
    }
}
