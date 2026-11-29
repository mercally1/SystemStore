using Microsoft.EntityFrameworkCore;
using ProductApp.Application.Interfaces.Repositories;
using ProductApp.Domain.Entities;
using ProductApp.Infrastructure.Data.AppDbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Infrastructure.Repositories
{
	public class ProductRepository(AppDbContext context) : IProductRepository
	{
		public async Task<IEnumerable<Product>> GetAllProductsAsync()
		{
			return await context.Products.ToListAsync();
		}

		public async Task<Product?> GetProductByIdAsync(int id)
		{
			return await context.Products.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task AddProductAsync(Product product)
		{
			await context.Products.AddAsync(product);
		}

		public Task UpdateProductAsync(Product product)
		{
			context.Products.Update(product);
			return Task.CompletedTask;
		}

		public Task DeleteProductAsync(Product product)
		{
			context.Products.Remove(product);
			return Task.CompletedTask;
		}
	}
}
