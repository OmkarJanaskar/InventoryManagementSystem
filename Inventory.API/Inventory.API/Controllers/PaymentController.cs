using Microsoft.AspNetCore.Mvc;
using Inventory.API.Services;
using Inventory.Core.Model;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : ControllerBase
    {
        private readonly RazorpayService _razorpayService;

        public PaymentController(RazorpayService razorpayService)
        {
            _razorpayService = razorpayService;
        }

        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
        {
            var order = _razorpayService.CreateOrder(request.Amount);

            return Ok(new
            {
                orderId = order["id"].ToString(),
                amount = order["amount"],
                currency = order["currency"]
            });
            }
    }
}