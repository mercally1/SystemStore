using AutoMapper;
using ProductApp.Application.Dtos;
using ProductApp.Application.Interfaces;
using ProductApp.Application.Interfaces.Repositories;
using ProductApp.Application.Interfaces.Services;
using ProductApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ProductApp.Application.Services
{
	public class UserService(IUserRepository userRepository, IUnitOfWork unitOfWork, IMapper mapper) : IUserService
	{
		public async Task<IEnumerable<UserDto>> GetAllUserAsync()
		{
			var user = await userRepository.GetAllAsync();
			return mapper.Map<IEnumerable<UserDto>>(user);
		}

		public async Task<UserDto> GetUserByIdAsync(int dto)
		{
			var users = await userRepository.GetUserByIdAsync(dto);
			if (users == null)
				return null;
			return mapper.Map<UserDto>(dto);
		}

		public async Task<UserDto> CreateUserAsync(UserCreateDto createDto)
		{
			var user = mapper.Map<User>(createDto);
			await userRepository.CreateAsync(user);

			var result = await unitOfWork.SaveChangesAsync();
			if (result <= 0)
				throw new Exception("failed to create user");

			return mapper.Map<UserDto>(user);
		}

		public async Task<bool> UpdateUserAsync(int id, UserUpdateDto userUpdateDto)
		{
			var updateUser = await userRepository.GetUserByIdAsync(id);
			if (updateUser == null)
				return false;

			mapper.Map(userUpdateDto, updateUser);

			updateUser.DateLastAccessAt = DateTime.Now;
			await userRepository.UpdateUserAsync(updateUser);
			var result = await unitOfWork.SaveChangesAsync();
			return result <= 0;
		}

		public async Task<bool> DeleteUserAsync(int id)
		{
			var deleteUser = await userRepository.GetUserByIdAsync(id);
			if (deleteUser == null)
				return false;
			await userRepository.DeleteAsync(deleteUser);
			var	delete = await unitOfWork.SaveChangesAsync();
			return delete > 0;
		}
	}
}
