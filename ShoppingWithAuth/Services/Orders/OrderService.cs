using Microsoft.EntityFrameworkCore;
using ShoppingWithAuth.Common;
using ShoppingWithAuth.Data;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly DataContext _db;

        public OrderService(DataContext db)
        {
            _db = db;
        }

        public Result<Order> Checkout(int userId, CheckoutDto req)
        {
            if (string.IsNullOrWhiteSpace(req.ShippingAddress))
                return Result<Order>.BadRequest("Shipping address is required.");

            var cartItems = _db.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == userId && ci.OrderId == null)
                .ToList();

            if (!cartItems.Any())
                return Result<Order>.BadRequest("Cart is empty.");

            foreach (var item in cartItems)
            {
                if (item.Product.Stock < item.Quantity)
                    return Result<Order>.BadRequest($"Not enough stock for '{item.Product.Name}'.");
            }

            var order = new Order
            {
                UserId = userId,
                TotalPrice = cartItems.Sum(ci => ci.Product.Price * ci.Quantity),
                ShippingAddress = req.ShippingAddress,
                Status = "Pending"
            };
            _db.Orders.Add(order);
            _db.SaveChanges();

            foreach (var item in cartItems)
            {
                item.OrderId = order.Id;
                item.UpdatedAt = DateTime.UtcNow;
                item.Product.Stock -= item.Quantity;
                item.Product.UpdatedAt = DateTime.UtcNow;
            }
            _db.SaveChanges();

            var created = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .First(o => o.Id == order.Id);
            return Result<Order>.Ok(created);
        }

        public Result<List<Order>> GetOrders(int userId)
        {
            var orders = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
            return Result<List<Order>>.Ok(orders);
        }

        public Result<Order> GetOrder(int userId, int orderId)
        {
            var order = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.Id == orderId && o.UserId == userId);
            if (order == null)
                return Result<Order>.NotFound("Order not found.");
            return Result<Order>.Ok(order);
        }

        public Result<Order> CancelOrder(int userId, int orderId)
        {
            var order = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.Id == orderId && o.UserId == userId);
            if (order == null)
                return Result<Order>.NotFound("Order not found.");
            if (order.Status != "Pending")
                return Result<Order>.BadRequest("Only pending orders can be cancelled.");

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            foreach (var item in order.Items)
            {
                item.Product.Stock += item.Quantity;
                item.Product.UpdatedAt = DateTime.UtcNow;
            }
            _db.SaveChanges();
            return Result<Order>.Ok(order);
        }

        public Result<Order> UpdateStatus(int orderId, string status)
        {
            var allowed = new[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };
            if (!allowed.Contains(status))
                return Result<Order>.BadRequest($"Invalid status. Allowed: {string.Join(", ", allowed)}");

            var order = _db.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                return Result<Order>.NotFound("Order not found.");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            return Result<Order>.Ok(order);
        }
    }
}
