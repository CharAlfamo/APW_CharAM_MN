
using APW.Architecture.Providers;
using APW.Models;
using APW.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace APW.Web.Controllers;
public class CategoryController : Controller
{
     private readonly ILogger<CategoryController> _logger;
    private readonly IWrapperServiceProvider _serviceProvider;

    public CategoryController(ILogger<CategoryController> logger, IWrapperServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }
    public async Task<IActionResult> Index()
    {

        var data = await _serviceProvider.GetDataAsync<ComplexObject>("https://localhost:7023/ProductApi") as ComplexObject;
        var content = JsonProvider.Serialize(data.Entities);
        var result = JsonProvider.DeserializeSimple<IEnumerable<object>>(content);
        return View(result);
    }
}
