using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Products;

public class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task<bool> ExecuteAsync(int productId, int newQuantity, CancellationToken cancellationToken = default)
    {
        if (productId <= 0)
            throw new ArgumentException("El ID del producto debe ser mayor a cero.", nameof(productId));

        if (newQuantity < 0)
            throw new ArgumentException("La cantidad no puede ser negativa.", nameof(newQuantity));

        return await repository.UpdateStockAsync(productId, newQuantity, cancellationToken);
    }
}
