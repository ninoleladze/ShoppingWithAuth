using ShoppingWithAuth.Common;

namespace ShoppingWithAuth.Models
{
    public class CartItem : Entity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public int? OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
