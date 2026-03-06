using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for updating an existing product's information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the update of an existing product's details.
    /// </summary>
    /// <param name="product">The product domain object with updated values.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
