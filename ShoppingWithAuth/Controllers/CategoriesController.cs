using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingWithAuth.Common;
using ShoppingWithAuth.Data;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly DataContext _db;

        public CategoriesController(DataContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _db.Categories.ToList();
            return Ok(Result<List<Category>>.Ok(categories));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] CreateCategoryDto req)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                return BadRequest(Result<Category>.BadRequest("Name is required."));
            if (_db.Categories.Any(c => c.Name == req.Name))
                return BadRequest(Result<Category>.BadRequest("Category already exists."));

            var category = new Category { Name = req.Name };
            _db.Categories.Add(category);
            _db.SaveChanges();
            return Ok(Result<Category>.Ok(category));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var category = _db.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound(Result<bool>.NotFound("Category not found."));

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return Ok(Result<bool>.Ok(true));
        }
    }

    public record CreateCategoryDto(string Name);
}
