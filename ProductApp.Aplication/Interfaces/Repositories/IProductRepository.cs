
using ProductApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Application.Interfaces.Repositories
{
	public interface IProductRepository
	{
		Task<IEnumerable<Product>> GetAllProductsAsync();

		Task<Product?> GetProductByIdAsync(int id);
		
		Task AddProductAsync(Product product);

		Task UpdateProductAsync(Product product);

		Task DeleteProductAsync(Product product);
	}
}
