namespace UtmMarket.Core.UseCases;

/// <summary>
/// Use case for performing a partial and atomic update of a product's stock.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the update of a product's stock levels.
    /// </summary>
    /// <param name="productId">The identifier of the product to update.</param>
    /// <param name="newQuantity">The new total quantity in stock.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>True if the update was successful; otherwise, false.</returns>
    Task<bool> ExecuteAsync(int productId, int newQuantity, CancellationToken cancellationToken = default);
}
