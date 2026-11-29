using ProductApp.Application.Interfaces;
using ProductApp.Infrastructure.Data.AppDbContext;

namespace ProductApp.Infrastructure
{
	internal class UnitOfWork(AppDbContext context) : IUnitOfWork
	{
		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return await context.SaveChangesAsync(cancellationToken);
		}
	}
}
