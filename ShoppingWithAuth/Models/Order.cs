using ShoppingWithAuth.Common;

namespace ShoppingWithAuth.Models
{
    public class Order : Entity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public List<CartItem> Items { get; set; } = new();
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";
        public required string ShippingAddress { get; set; }

    }
}
