using ShoppingWithAuth.Common;

namespace ShoppingWithAuth.Models
{
    public class Category : Entity
    {
        public required string Name { get; set; }
        public List<Product> Products { get; set; } = new();
    }
}
