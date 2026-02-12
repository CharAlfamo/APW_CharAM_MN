using APW.Data.Repositories;
using APW.Models;

namespace APW.Business;

public interface IProductBusiness
{
    Task<bool> CreateProductAsync(Product product);
    Task<IEnumerable<Product>> GetProductsAsync();
}

public class ProductBusiness(IProductRepository productRepository) : IProductBusiness
{
    ///<summary>
    ///
    /// </summary>
    /// <param name="product"></param>
    /// <returns></returns>
    public async Task<bool> CreateProductAsync(Product product)
    {
        // service to validate the CC has funds
        // business logic here
        return await productRepository.CreateAsync(product);
    }

    /// <summary>
    /// Asynchronously retrieves a collection of products.
    /// </summary>
    /// <remarks>This method fetches all available products from the underlying data source. The returned
    /// collection may be empty if no products are found. </remarks>
    /// <returns>A task that represents the asynchronous operation. The task result contains an IEnumerable{T} of Product
    /// objects representing the products. </returns>
    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        return await productRepository.ReadAsync();
    }
}