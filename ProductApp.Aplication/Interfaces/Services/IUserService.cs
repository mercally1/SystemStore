using ProductApp.Application.Dtos;

namespace ProductApp.Application.Interfaces.Services
{
	public interface IUserService
	{
		Task<IEnumerable<UserDto>> GetAllUserAsync();

		Task<UserDto> GetUserByIdAsync(int dto);

		Task<UserDto> CreateUserAsync(UserCreateDto dto);

		Task<bool> UpdateUserAsync(int id, UserUpdateDto userUpdateDto);

		Task<bool> DeleteUserAsync(int id);
	}
}
