using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProductApp.Application.Dtos
{
	public class UserDto
	{
		public int IdUser { get; set; }
		public string firstName { get; set; } = string.Empty;
		public string lastName { get; set; } = string.Empty;
		public string Role { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public DateTime DateCreationAt { get; set; }
		public DateTime DateLastAccessAt { get; set; }
	}
}
