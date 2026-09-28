using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingWithAuth.DTOs.Product;
using ShoppingWithAuth.Services.Orders;
using System.Security.Claims;

namespace ShoppingWithAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost("checkout")]
        public IActionResult Checkout(CheckoutDto req)
        {
            var result = _orderService.Checkout(GetUserId(), req);
            return StatusCode(result.Status, result);
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            var result = _orderService.GetOrders(GetUserId());
            return StatusCode(result.Status, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var result = _orderService.GetOrder(GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/cancel")]
        public IActionResult CancelOrder(int id)
        {
            var result = _orderService.CancelOrder(GetUserId(), id);
            return StatusCode(result.Status, result);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateStatus(int id, [FromBody] UpdateStatusDto req)
        {
            var result = _orderService.UpdateStatus(id, req.Status);
            return StatusCode(result.Status, result);
        }
    }

    public record UpdateStatusDto(string Status);
}
