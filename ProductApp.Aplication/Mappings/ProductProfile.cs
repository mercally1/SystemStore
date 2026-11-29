using AutoMapper;
using ProductApp.Application.Dtos;
using ProductApp.Domain.Entities;

namespace ProductApp.Application.Mappings
{
	public class ProductProfile : Profile
	{
		public ProductProfile()
		{
			CreateMap<Product, ProductDto>();
			CreateMap<ProductCreateDto, Product>();
			CreateMap<ProductUpdateDto, Product>();
		}
	}
}
