using AutoMapper;
using Talabat.Core.Entities;
using Talabat.APIs.DTOs;

namespace Talabat.APIs.Helpers
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDTO>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.ProductBrand.Name))
                .ForMember(d => d.Category, o => o.MapFrom( s => s.ProductCategory.Name))
                .ForMember(d=>d.PictureUrl,o=>o.MapFrom<ProductPictureUrlResolver>());
        }
    }
}
