using APW.Architecture.Providers;
using APW.Business;
using APW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Numerics;
namespace APW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductApiController(ILogger<ProductApiController> logger, IProductBusiness business) : ApiControllerBase
    {
        private readonly ILogger<ProductApiController> _logger = logger;

        ///<summary>
        /// Retrieves a collection of products asynchronously.
        /// </summary>
        /// <remarks>This method fetches the list of products by invoking the business logic layer. The
        /// returned collection may be empty if no products are available. </remarks>
        /// <returns>A task that represents the asynchronous operation. The task result contains an IEnumerable{T} of Product
        /// objects .< /returns>
        [HttpGet]
        public async Task<ComplexObject> Get()
        {
            _logger.LogInformation("Getting products from ProductApiController");
            var results = await business.GetProductsAsync();
            return CreateComplexObject<Product>(results);
        }
        [HttpPost]
        public async Task<ComplexObject> Save([FromBody] string complex)
        {

            _logger.LogInformation("Getting products from ProductApiController");
            var product = JsonProvider.DeserializeSimple<Product>(complex);
            var results = await business.CreateProductAsync(product);
            return CreateComplexObject(results);
        }
    }
}
