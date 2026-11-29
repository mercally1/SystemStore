using Microsoft.AspNetCore.Mvc;
using ProductApp.Application.Dtos;
using ProductApp.Application.Interfaces.Services;

namespace ProductApp.WebApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductController(IProductService productService) : Controller
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
		{
			var products = await productService.GetAllProductsAsync();
			return Ok(products);
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<ProductDto>> GetProductById(int id)
		{
			var product = await productService.GetProductByIdAsync(id);
			if (product == null)

				return NotFound();

			return Ok(product);
		}

		[HttpPost]
		public async Task<ActionResult<ProductDto>> CreateProduct(ProductCreateDto productDto)
		{
			var createdProduct = await productService.CreateProductAsync(productDto);
			return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id }, createdProduct);
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdateProduct(int id, ProductUpdateDto productDto)
		{
			var updatedProduct = await productService.UpdateProductAsync(id, productDto);
			if (updatedProduct == null)
				return NotFound();

			return Ok(updatedProduct);
		}

		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeleteProduct(int id)
		{
			var result = await productService.DeleteProductAsync(id); 
			if (!result)
				return NotFound();
			return NoContent();
		}
	}
}
