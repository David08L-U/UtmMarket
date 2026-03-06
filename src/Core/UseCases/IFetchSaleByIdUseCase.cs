using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific sale record by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a sale by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The Sale domain object if found; otherwise, null.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
