using APW.Architecture;
using APW.Architecture.Providers;
using APW.Models;
using APW.Web.Models;
using APW.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace APW.Web.Controllers
{
    public class ProductController : APWControllerBase
    {
        public ProductController(ILogger<ProductController> logger, IWrapperServiceProvider serviceProvider)
        : base(logger, serviceProvider)
        {

        }

        public async Task<IActionResult> Index()
        {
            return View(await GetAsync("https://localhost:7023/ProductApi"));
        }

        public async Task<IActionResult> Save([FromBody] ProductViewModel model)
        {
            return View(await PostAsync<ProductViewModel>("https://localhost:7023/ProductApi", model ));
        }
    }
}
