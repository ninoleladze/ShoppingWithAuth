using ShoppingWithAuth.Common;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Models;

namespace ShoppingWithAuth.Services.Cart
{
    public interface ICartService
    {
        Result<List<CartItem>> GetCart(int userId);
        Result<CartItem> AddToCart(int userId, AddToCartDto req);
        Result<CartItem> UpdateQuantity(int userId, int cartItemId, int quantity);
        Result<bool> RemoveFromCart(int userId, int cartItemId);
        Result<bool> ClearCart(int userId);
    }
}
