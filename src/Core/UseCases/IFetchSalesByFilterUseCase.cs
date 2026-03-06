using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for searching sales based on advanced criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the search of sales matching the provided criteria.
    /// </summary>
    /// <param name="filter">The filtering criteria.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>An asynchronous stream of matching Sale domain objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
