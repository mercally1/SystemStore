using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductApp.Application.Interfaces;
using ProductApp.Application.Interfaces.Repositories;
using ProductApp.Infrastructure.Repositories;

namespace ProductApp.Infrastructure
{
	public static class DependecyInjection
	{
		public static IServiceCollection AddInfrastructureDependencies(
			this IServiceCollection services,
			IConfiguration configuration)
		{

			// Register DbContext

			services.AddDbContext<Data.AppDbContext.AppDbContext> (options =>
			{
				options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));
			});

			// Register repositories

			services.AddScoped<IProductRepository, ProductRepository>();

			services.AddScoped<IUserRepository, UserRepository>();

			services.AddScoped<IUnitOfWork, UnitOfWork>();

			return services;
		}
	}
}
