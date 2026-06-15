using AutoMapper;
using Firmeza.Api.DTOs;
using Firmeza.Domain.Entities;

namespace Firmeza.Api.Mapping;

public class ApiMappingProfile : Profile
{
    public ApiMappingProfile()
    {
        CreateMap<Product, ProductDto>();
        CreateMap<ProductCreateDto, Product>();
        CreateMap<Customer, CustomerDto>();
        CreateMap<CustomerCreateDto, Customer>();
        CreateMap<SaleDetail, SaleDetailDto>()
            .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product!.Name));
        CreateMap<Sale, SaleDto>()
            .ForCtorParam("CustomerName", opt => opt.MapFrom(src => src.Customer!.FullName))
            .ForCtorParam("Details", opt => opt.MapFrom(src => src.Details));
    }
}
