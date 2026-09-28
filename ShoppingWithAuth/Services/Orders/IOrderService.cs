using ShoppingWithAuth.Common;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Services.Orders
{
    public interface IOrderService
    {
        Result<Order> Checkout(int userId, CheckoutDto req);
        Result<List<Order>> GetOrders(int userId);
        Result<Order> GetOrder(int userId, int orderId);
        Result<Order> CancelOrder(int userId, int orderId);
        Result<Order> UpdateStatus(int orderId, string status);
    }
}
