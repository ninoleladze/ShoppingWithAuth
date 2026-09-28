using ShoppingWithAuth.Common;

namespace ShoppingWithAuth.Models
{
    public class User : Entity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }

        public string Role { get; set; } = "User";
        public bool IsVerified { get; set; } = false;
        public string? VerificationCode { get; set; }
        public string? ResetPasswordCode { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

    }
}
