using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for orchestrating the creation and persistence of a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the creation of a new sale.
    /// </summary>
    /// <param name="sale">The Sale domain object to create.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The created Sale domain object with its generated identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
