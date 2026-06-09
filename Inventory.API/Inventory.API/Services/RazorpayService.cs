using Razorpay.Api;
using Microsoft.Extensions.Configuration;

namespace Inventory.API.Services
{
    public class RazorpayService
    {
        private readonly IConfiguration _configuration;

        public RazorpayService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Order CreateOrder(decimal amount)
        {
            var key = _configuration["Razorpay:Key"];
            var secret = _configuration["Razorpay:Secret"];

            RazorpayClient client = new RazorpayClient(key, secret);

            Dictionary<string, object> options = new Dictionary<string, object>();

            options.Add("amount", amount * 100); 
            options.Add("currency", "INR");
            options.Add("receipt", "order_" + Guid.NewGuid().ToString("N").Substring(0, 10));

            Order order = client.Order.Create(options);

            return order;
        }
    }
}
