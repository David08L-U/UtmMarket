using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for searching products based on dynamic filters.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes the search of products matching the provided criteria.
    /// </summary>
    /// <param name="filter">The filtering criteria.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>An asynchronous stream of matching products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
