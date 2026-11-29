using AutoMapper;
using ProductApp.Application.Dtos;
using ProductApp.Domain.Entities;

namespace ProductApp.Application.Mappings
{
	public class UserProfile : Profile
	{
		public UserProfile() 
		{
			CreateMap<User, UserDto>();
			CreateMap<UserCreateDto, User>();
			CreateMap<UserUpdateDto, User>();
		}
	}
}
