using APW.Models;
using APW.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace APW.API.Controllers;
public class ApiControllerBase : ControllerBase
{
    protected ComplexObject CreateComplexObject<T>(IEnumerable<T> entities) where T : IEntity => new()
    {
        Entities = entities as IEnumerable<object> ?? [],
    };

    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="result"></param>
    /// <returns></returns>

    protected ComplexObject CreateComplexObject(bool result) => new()
    {

        Success = result,
        Errors = [],
        Entities = [],
    };
}
