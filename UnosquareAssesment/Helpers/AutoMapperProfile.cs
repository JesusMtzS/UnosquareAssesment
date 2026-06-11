using AutoMapper;
using UnosquareAssesment.Models.DTOs;
using UnosquareAssesment.Models.Entities;

namespace UnosquareAssesment.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();
        }
    }
}
