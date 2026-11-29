using AutoMapper;
using ProductApp.Application.Dtos;
using ProductApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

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
