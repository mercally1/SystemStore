using AutoMapper;
using ProductApp.Application.Dtos;
using ProductApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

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
