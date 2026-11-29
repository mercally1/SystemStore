using Microsoft.Extensions.DependencyInjection;
using ProductApp.Application.Interfaces.Services;
using ProductApp.Application.Mappings;
using ProductApp.Application.Services;

namespace ProductApp.Application
{
	public static class DependecyInjection
	{
		public static IServiceCollection AddApplicationDependencies(
			this IServiceCollection services)
		{
			services.AddAutoMapper(cfg =>
			{
				cfg.AddProfile<ProductProfile>();
			});

			//Register los services

			services.AddScoped<IProductService, ProductService>();

			services.AddScoped<IUserService, UserService>();

			return services;
		}
	}
}
