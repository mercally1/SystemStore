using AutoMapper;
using ProductApp.Application.Dtos;
using ProductApp.Application.Interfaces;
using ProductApp.Application.Interfaces.Repositories;
using ProductApp.Application.Interfaces.Services;
using ProductApp.Domain.Entities;

namespace ProductApp.Application.Services
{
	public class ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork, IMapper mapper) 
	: IProductService
	{
		public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
		{
			var products = await productRepository.GetAllProductsAsync();
			return mapper.Map<IEnumerable<ProductDto>>(products);
		}

		public async Task<ProductDto> GetProductByIdAsync(int id)
		{
			var product = await productRepository.GetProductByIdAsync(id);
			if (product == null)
				return null;
			return mapper.Map<ProductDto>(product);
		}

		public async Task<ProductDto> CreateProductAsync(ProductCreateDto productDto)
		{
			var product = mapper.Map<Product>(productDto);

			await productRepository.AddProductAsync(product);

			var result = await unitOfWork.SaveChangesAsync();
			if (result <= 0)
				throw new Exception("Failed to create product.");
			return mapper.Map<ProductDto>(product);
		}  

		public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto productDto)
		{
			var product = await productRepository.GetProductByIdAsync(id);
			if(product == null)
				return false;

			mapper.Map(productDto, product);

			product.UpdateAt = DateTime.UtcNow;
			await productRepository.UpdateProductAsync(product);
			var result = await unitOfWork.SaveChangesAsync();
			return result > 0;
		}

		public async Task<bool> DeleteProductAsync(int id)
		{
			var product = await productRepository.GetProductByIdAsync(id);
			if(product == null)
				return false;
			await productRepository.DeleteProductAsync(product);

			var result = await unitOfWork.SaveChangesAsync();
			return result > 0;
		
		}

	}
}
