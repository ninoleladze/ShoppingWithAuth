using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Services.Cart;
using System.Security.Claims;

namespace ShoppingWithAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public IActionResult GetCart()
        {
            var result = _cartService.GetCart(GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpPost]
        public IActionResult AddToCart(AddToCartDto req)
        {
            var result = _cartService.AddToCart(GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{cartItemId}")]
        public IActionResult UpdateQuantity(int cartItemId, [FromBody] UpdateQuantityDto req)
        {
            var result = _cartService.UpdateQuantity(GetUserId(), cartItemId, req.Quantity);
            return StatusCode(result.Status, result);
        }

        [HttpDelete("{cartItemId}")]
        public IActionResult RemoveFromCart(int cartItemId)
        {
            var result = _cartService.RemoveFromCart(GetUserId(), cartItemId);
            return StatusCode(result.Status, result);
        }

        [HttpDelete]
        public IActionResult ClearCart()
        {
            var result = _cartService.ClearCart(GetUserId());
            return StatusCode(result.Status, result);
        }
    }

    public record UpdateQuantityDto(int Quantity);
}
