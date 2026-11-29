using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProductApp.Domain.Entities
{
	public class User
	{
		[Key]
		public int IdUser { get; set; }

		[Required]
		[MinLength(1)]
		[MaxLength(255)]
		public string firstName { get; set; } = string.Empty;

		[Required]
		[MinLength(1)]
		[MaxLength(255)]
		public string lastName { get; set; } = string.Empty;

		[Required]
		[MinLength(1)]
		[MaxLength(255)]
		public string Role { get; set; } = string.Empty;

		[Required(ErrorMessage = "La contraseña es obligatoria.")]
		[MinLength(8, ErrorMessage = "Debe contener al menos 8 caracteres.")]
		[DataType(DataType.Password)]
		public string Password { get; set; } = string.Empty;

		[Required(ErrorMessage = "El correo electrónico es obligatorio.")]
		[EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
		[MaxLength(150)]
		public string Email { get; set; } = string.Empty;

		public DateTime DateCreationAt { get; set; }

		public DateTime DateLastAccessAt { get; set; } 

	}
}
