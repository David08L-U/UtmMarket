using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific product by its identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a product by ID.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The product if found; otherwise, null.</returns>
    Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
