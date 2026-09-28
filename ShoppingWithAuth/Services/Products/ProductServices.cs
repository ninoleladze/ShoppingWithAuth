using Microsoft.EntityFrameworkCore;
using ShoppingWithAuth.Common;
using ShoppingWithAuth.Data;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Services.Products
{
    public class ProductServices : IProductServices
    {
        private readonly DataContext _db;

        public ProductServices(DataContext db)
        {
            _db = db;
        }

        public Result<object> GetAll(ProductFilterDto filter)
        {
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 10;
            if (filter.PageSize > 100) filter.PageSize = 100;

            var query = _db.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(p => p.Name.Contains(filter.Search) || p.Description.Contains(filter.Search));
            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            var total = query.Count();
            var items = query
                .OrderBy(p => p.Name)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return Result<object>.Ok(new { total, page = filter.Page, pageSize = filter.PageSize, items });
        }

        public Result<Product> GetById(int id)
        {
            var product = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Result<Product>.NotFound("Product not found.");
            return Result<Product>.Ok(product);
        }

        public Result<Product> Create(CreateProductDto req)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                return Result<Product>.BadRequest("Name is required.");
            if (req.Price <= 0)
                return Result<Product>.BadRequest("Price must be greater than 0.");
            if (req.Stock < 0)
                return Result<Product>.BadRequest("Stock cannot be negative.");
            if (!_db.Categories.Any(c => c.Id == req.CategoryId))
                return Result<Product>.NotFound("Category not found.");

            var product = new Product
            {
                Name = req.Name,
                Description = req.Description,
                Price = req.Price,
                ImageUrl = req.ImageUrl,
                Stock = req.Stock,
                CategoryId = req.CategoryId
            };
            _db.Products.Add(product);
            _db.SaveChanges();
            return Result<Product>.Ok(product);
        }

        public Result<Product> Update(int id, UpdateProductDto req)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Result<Product>.NotFound("Product not found.");

            if (req.Name != null) product.Name = req.Name;
            if (req.Description != null) product.Description = req.Description;
            if (req.Price.HasValue)
            {
                if (req.Price.Value <= 0) return Result<Product>.BadRequest("Price must be greater than 0.");
                product.Price = req.Price.Value;
            }
            if (req.ImageUrl != null) product.ImageUrl = req.ImageUrl;
            if (req.Stock.HasValue)
            {
                if (req.Stock.Value < 0) return Result<Product>.BadRequest("Stock cannot be negative.");
                product.Stock = req.Stock.Value;
            }
            if (req.CategoryId.HasValue)
            {
                if (!_db.Categories.Any(c => c.Id == req.CategoryId.Value))
                    return Result<Product>.NotFound("Category not found.");
                product.CategoryId = req.CategoryId.Value;
            }

            product.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return Result<Product>.Ok(product);
        }

        public Result<bool> Delete(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return Result<bool>.NotFound("Product not found.");

            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return Result<bool>.Ok(true);
        }
    }
}
