using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopHere_ApplicationLayer.DTOs;
using ShopHere_ApplicationLayer.Service_Interfaces.ProductService;

namespace ShopHere_APILayer.Controllers.ProductController
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
                
        }
        [Authorize(Roles = "Customer")] 
        [HttpGet("all")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to fetch products: {ex.Message}" });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto dto)
        {
            try
            {
                var product = await _productService.AddProductAsync(dto);
                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to add product: {ex.Message}" });
            }
        }
    }
}
