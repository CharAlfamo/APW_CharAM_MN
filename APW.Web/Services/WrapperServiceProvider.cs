using APW.Architecture;
using APW.Architecture.Providers;

namespace APW.Web.Services;

public interface IWrapperServiceProvider
{
    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="endpoint"></param>
    /// <returns></returns> 
    Task<object> GetDataAsync<T>(string endpoint) where T : class;
    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="endpoint"></param>
    /// <param name="content"></param>
    /// <returns></returns>
    Task<object> PostDataAsync<T>(string endpoint, string content) where T : class;
}

public class WrapperServiceProvider(IRestProvider restProvider) : IWrapperServiceProvider
{
    private readonly IRestProvider _restProvider = restProvider;

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="endpoint"></param>
        /// <returns></returns> 
    public async Task<object> GetDataAsync<T>(string endpoint) where T : class
    {
        var content = await _restProvider.GetAsync(endpoint, id: null);
        return JsonProvider.DeserializeSimple<T>(content) ?? default;
    }

    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="endpoint"></param>
    /// <param name="content"></param>
    /// <returns></returns>

    public async Task<object> PostDataAsync<T>(string endpoint, string content) where T : class
    {

        var result = await _restProvider.PostAsync(endpoint, content);
        return JsonProvider.DeserializeSimple<T>(content) ?? default;
    }

}