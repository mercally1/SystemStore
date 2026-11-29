using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Application.Dtos;
using ProductApp.Application.Interfaces.Services;
using ProductApp.Domain.Entities;

namespace ProductApp.WebApi.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class UserController(IUserService userService) : Controller
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<UserDto>>> GetAllUserAsync()
		{
			var user = await userService.GetAllUserAsync();
			return Ok(user);
		}

		[HttpGet("{id : int}")]
		public async Task<ActionResult<User>> GetUserByIdAsync(int id)
		{
			var user = await userService.GetUserByIdAsync(id);
			if (user == null)
				return NotFound();
			return Ok(user);
		}

		[HttpPost]
		public async Task<ActionResult<UserDto>> CreateUserAsync(UserCreateDto createDto)
		{
			var user = await userService.CreateUserAsync(createDto);
			
			return CreatedAtAction(nameof(GetUserByIdAsync), new {id = user.IdUser}, user);
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdateUserAsync(int id, UserUpdateDto userUpdate)
		{
			var updateUser = await userService.UpdateUserAsync(id, userUpdate);
			if (updateUser == null)
				return NotFound();
			return Ok(updateUser);
		}

		[HttpDelete("{int:id}")]
		public async Task<ActionResult<User>> DeleteUserAsync(int id)
		{
			var deleteuser = await userService.DeleteUserAsync(id);
			if (!deleteuser)
				return NotFound();
			return Ok(deleteuser);
		}




	}
}
