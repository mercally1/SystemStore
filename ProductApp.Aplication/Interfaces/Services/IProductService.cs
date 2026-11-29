using ProductApp.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Application.Interfaces.Services
{
	public interface IProductService
	{
		Task<IEnumerable<ProductDto>> GetAllProductsAsync();

		Task<ProductDto> GetProductByIdAsync(int id);

		Task<ProductDto> CreateProductAsync(ProductCreateDto productDto);

		Task<bool> UpdateProductAsync(int id, ProductUpdateDto productDto);

		Task<bool> DeleteProductAsync(int id);
	}
}
