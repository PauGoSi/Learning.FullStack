using Microsoft.AspNetCore.Mvc;
using Learning.DTOs;

namespace Learning.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class  ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _productService.GetProducts();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _productService.GetProductById(id);

            if (product is null)
            {
                return NotFound($"Product with ID {id} was not found."); // Returnerer HTTP 404
            }

            return Ok(product);
        }

        [HttpPatch("{id}/price")]
        public IActionResult UpdateProductPrice (int id, UpdateProductPriceDto dto)
        {
            var success = _productService.UpdateProductPrice(id, dto.NewPrice);

            if (!success)
            {
                return NotFound($"Product with ID {id} was not found."); // Returnerer HTTP 404

            } else
            {
                return NoContent(); //Returner HTTP 204
            }

        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            _productService.AddProduct(product);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.Id },
                product
            );
        }
    }
}