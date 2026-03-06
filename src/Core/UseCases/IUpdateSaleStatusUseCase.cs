using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for updating only the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the status update for a specific sale.
    /// </summary>
    /// <param name="saleId">The identifier of the sale to update.</param>
    /// <param name="status">The new status for the sale.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ExecuteAsync(int saleId, SaleStatus status, CancellationToken cancellationToken = default);
}
