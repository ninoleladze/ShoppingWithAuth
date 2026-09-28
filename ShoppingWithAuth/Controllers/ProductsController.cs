using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Services.Products;

namespace ShoppingWithAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductServices _productServices;

        public ProductsController(IProductServices productServices)
        {
            _productServices = productServices;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] ProductFilterDto filter)
        {
            var result = _productServices.GetAll(filter);
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _productServices.GetById(id);
            return StatusCode(result.Status, result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(CreateProductDto req)
        {
            var result = _productServices.Create(req);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, UpdateProductDto req)
        {
            var result = _productServices.Update(id, req);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var result = _productServices.Delete(id);
            return StatusCode(result.Status, result);
        }
    }
}
