using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for creating a new product in the catalog.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the creation of a new product record.
    /// </summary>
    /// <param name="product">The product domain object to create.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
