using Microsoft.AspNetCore.Mvc;
using MiniEcommerce.Application.Products.DTOs;
using MiniEcommerce.Application.Products.Services;

namespace MiniEcommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        public ProductsController(IProductService productService, IOrderService orderService)
        {
            _productService = productService;
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            await _productService.CreateProductAsync(request);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            var products = await _productService.GetAllProductsAsync(pageNumber, pageSize);
            return Ok(products);
        }


    }
}
