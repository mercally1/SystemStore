using ProductApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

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
