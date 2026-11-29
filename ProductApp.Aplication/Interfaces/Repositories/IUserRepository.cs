using ProductApp.Domain.Entities;

namespace ProductApp.Application.Interfaces.Repositories
{
	public interface IUserRepository
	{
		Task<IEnumerable<User>> GetAllAsync();

		Task<User> GetUserByIdAsync(int id);
		
		Task CreateAsync(User user);

		Task DeleteAsync(User user);

		Task UpdateUserAsync(User updateUser);
	}
}
