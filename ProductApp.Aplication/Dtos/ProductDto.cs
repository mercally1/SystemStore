using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProductApp.Application.Dtos
{
	public class ProductDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public DateTime CreationAt { get; set; } = DateTime.UtcNow;
		public DateTime? UpdateAt { get; set; }
	}
}
