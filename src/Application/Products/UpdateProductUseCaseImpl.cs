using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Products;

public class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (product.ProductID <= 0)
            throw new ArgumentException("El ID del producto debe ser mayor a cero.", nameof(product));

        if (string.IsNullOrWhiteSpace(product.SKU))
            throw new ArgumentException("El SKU del producto no puede estar vacío.", nameof(product));

        if (product.Price <= 0)
            throw new ArgumentException("El precio del producto debe ser mayor a cero.", nameof(product));

        var existing = await repository.GetByIdAsync(product.ProductID, cancellationToken);
        if (existing is null)
            throw new KeyNotFoundException($"No se encontró el producto con ID: {product.ProductID}");

        await repository.UpdateAsync(product, cancellationToken);
    }
}
