using Inventory.Core.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/Products")]
    public class ClientProductController :ControllerBase
    {
        private readonly IClientProductRepository _clientProductRepository;
        public ClientProductController(IClientProductRepository clientProductRepository)
        {
            _clientProductRepository = clientProductRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _clientProductRepository.GetProductAsync();
            return Ok(products);
        }
    }
}
