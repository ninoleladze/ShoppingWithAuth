using Microsoft.EntityFrameworkCore;
using ShoppingWithAuth.Common;
using ShoppingWithAuth.Data;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Services.Cart
{
    public class CartService : ICartService
    {
        private readonly DataContext _db;

        public CartService(DataContext db)
        {
            _db = db;
        }

        public Result<List<CartItem>> GetCart(int userId)
        {
            var items = _db.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId && ci.OrderId == null)
                .ToList();
            return Result<List<CartItem>>.Ok(items);
        }

        public Result<CartItem> AddToCart(int userId, AddToCartDto req)
        {
            if (req.Quantity <= 0)
                return Result<CartItem>.BadRequest("Quantity must be greater than 0.");

            var product = _db.Products.FirstOrDefault(p => p.Id == req.ProductId);
            if (product == null)
                return Result<CartItem>.NotFound("Product not found.");

            var existing = _db.CartItems.FirstOrDefault(ci =>
                ci.UserId == userId && ci.ProductId == req.ProductId && ci.OrderId == null);

            if (existing != null)
            {
                if (product.Stock < existing.Quantity + req.Quantity)
                    return Result<CartItem>.BadRequest("Not enough stock.");
                existing.Quantity += req.Quantity;
                existing.UpdatedAt = DateTime.UtcNow;
                _db.SaveChanges();
                return Result<CartItem>.Ok(existing);
            }

            if (product.Stock < req.Quantity)
                return Result<CartItem>.BadRequest("Not enough stock.");

            var item = new CartItem
            {
                UserId = userId,
                ProductId = req.ProductId,
                Quantity = req.Quantity
            };
            _db.CartItems.Add(item);
            _db.SaveChanges();
            return Result<CartItem>.Ok(item);
        }

        public Result<CartItem> UpdateQuantity(int userId, int cartItemId, int quantity)
        {
            if (quantity <= 0)
                return Result<CartItem>.BadRequest("Quantity must be greater than 0.");

            var item = _db.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefault(ci => ci.Id == cartItemId && ci.UserId == userId && ci.OrderId == null);
            if (item == null)
                return Result<CartItem>.NotFound("Cart item not found.");
            if (item.Product.Stock < quantity)
                return Result<CartItem>.BadRequest("Not enough stock.");

            item.Quantity = quantity;
            item.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return Result<CartItem>.Ok(item);
        }

        public Result<bool> RemoveFromCart(int userId, int cartItemId)
        {
            var item = _db.CartItems.FirstOrDefault(ci =>
                ci.Id == cartItemId && ci.UserId == userId && ci.OrderId == null);
            if (item == null)
                return Result<bool>.NotFound("Cart item not found.");

            item.IsDeleted = true;
            item.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return Result<bool>.Ok(true);
        }

        public Result<bool> ClearCart(int userId)
        {
            var items = _db.CartItems
                .Where(ci => ci.UserId == userId && ci.OrderId == null)
                .ToList();
            foreach (var item in items)
            {
                item.IsDeleted = true;
                item.UpdatedAt = DateTime.UtcNow;
            }
            _db.SaveChanges();
            return Result<bool>.Ok(true);
        }
    }
}
