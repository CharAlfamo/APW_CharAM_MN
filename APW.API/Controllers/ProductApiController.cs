using APW.Data.Models;
using APW.Data.Repositories;
using APW.Models;
using Microsoft.AspNetCore.Mvc;

namespace APW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductApiController : ControllerBase
    {

        private readonly ILogger<ProductApiController> _logger;
        private readonly IProductRepository _productRepository;

        public ProductApiController(ILogger<ProductApiController> logger, IProductRepository productRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
        }

        [HttpGet(Name = "GetProducts")]
        public async Task<IActionResult> Get()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products);
        }
    }
}