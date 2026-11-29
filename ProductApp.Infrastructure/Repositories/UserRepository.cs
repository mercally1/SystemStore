using Microsoft.EntityFrameworkCore;
using ProductApp.Application.Interfaces.Repositories;
using ProductApp.Domain.Entities;
using ProductApp.Infrastructure.Data.AppDbContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp.Infrastructure.Repositories
{
	public class UserRepository(AppDbContext context) : IUserRepository
	{
		public async Task<IEnumerable<User>> GetAllAsync()
		{
			return await context.Users.ToListAsync();
		}

		public async Task<User> GetUserByIdAsync(int id)
		{
			return await context.Users.FirstOrDefaultAsync(user => user.IdUser == id);
		}
		public async Task CreateAsync(User user)
		{
			await context.Users.AddAsync(user);
		}

		public  Task UpdateUserAsync(User user)
		{
			context.Users.Update(user);
			return Task.CompletedTask;
		}

		public Task DeleteAsync(User user)
		{
			context.Users.Remove(user);
			return Task.CompletedTask;
		}
	}
}
