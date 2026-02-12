using APW.Architecture.Providers;
using APW.Models;
using APW.Web.Models;
using APW.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Security.Cryptography.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace APW.Web.Controllers;
public abstract class APWControllerBase(ILogger<ProductController> logger, IWrapperServiceProvider serviceProvider) : Controller
{
    /// <summary>
    protected ILogger<ProductController> Logger = logger;
    /// <summary>
    /// Asynchronously retrieves a collection of product view models from the specified endpoint.
    /// </summary>
    /// <remarks>The method retrieves data from the specified endpoint, processes it, and converts it into a
    /// collection of ProductViewModel objects. Ensure that the endpoint returns data in the expected format for
    /// successful deserialization. </remarks>
    /// <param name="entpoint">The endpoint from which to retrieve the data. Must be a valid URI string. </param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an IEnumerable{T} of
    /// ProductViewModel instances if the operation succeeds; otherwise, null if no data is available or the operation
    /// fails .< /returns>
    protected async Task<IEnumerable<ProductViewModel>?> GetAsync(string entpoint)
    {

        var data = await serviceProvider.GetDataAsync<ComplexObject>(entpoint) as ComplexObject;
        var content = JsonProvider.Serialize(data.Entities);
        var result = JsonProvider.DeserializeSimple<IEnumerable<ProductViewModel>>(content);
        return result;
    }

    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="endpoint"></param>
    /// <param name="viewModel"></param>
    /// <returns></returns>

    protected async Task<object> PostAsync<T>(string entpoint, T viewModel) where T : class
    {
        var content = JsonProvider.Serialize(viewModel);
        var result = await serviceProvider.PostDataAsync<T>(entpoint, content) as ComplexObject;
        return result;
    }

    /// <summary>
    /// Creates a new instance of the <see cref "ComplexObject"/> class with the specified entities and errors.
    /// </summary>
    /// <param name="entities">A collection of objects to be included in the <see cref="ComplexObject.Entities"/> property. </param>
    /// <param name="errors">An array of error messages to populate the <see cref="ComplexObject. Errors"/> property. </param>
    /// <returns>A <see cref="ComplexObject"/> initialized with the provided entities and errors. </returns>

    protected ComplexObject CreateComplexObject(IEnumerable<object> entities, string[] errors)
    {
        return new ComplexObject
        {
            Entities = entities,
            Errors = errors.ToList()
        };
    }
}

