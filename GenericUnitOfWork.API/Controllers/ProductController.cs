using GenericUnitOfWork.API.Interfaces;
using GenericUnitOfWork.Application.Interfaces.Repositories;
using GenericUnitOfWork.Application.ModelDtos;
using GenericUnitOfWork.Domain.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GenericUnitOfWork.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IUnitOfWork unitOfWork, IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllProducts()
        {
            var allProducts = await _productService.GetAllAsync();

            return Ok(allProducts);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] ProductDto product)
        {
            var productEntity = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            };

            await _productService.AddAsync(productEntity);

            return Ok("Kayit başarili");
        }
       
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            await _productService.DeleteAsync(id);

            return Ok("Kayit başarili");
        }
    }
}
