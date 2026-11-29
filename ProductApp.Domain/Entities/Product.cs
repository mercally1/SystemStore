using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProductApp.Domain.Entities
{
	public class Product
	{
		[Key]
		public int Id { get; set; }

		[Required]
		[MinLength(1), MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		[MaxLength(500)]
		public string Description { get; set; } = string.Empty;

		[Required]
		[Range(0 , 1000000)]
		public decimal Price { get; set; }

		public DateTime CreationAt { get; set; } = DateTime.UtcNow;

		public DateTime? UpdateAt { get; set; } 
	}
}
