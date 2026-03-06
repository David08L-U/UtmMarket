using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Products;

public class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (string.IsNullOrWhiteSpace(product.SKU))
            throw new ArgumentException("El SKU del producto no puede estar vacío.", nameof(product));

        if (product.Price <= 0)
            throw new ArgumentException("El precio del producto debe ser mayor a cero.", nameof(product));

        var existing = await repository.GetBySkuAsync(product.SKU, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException($"Ya existe un producto con el SKU: {product.SKU}");

        await repository.AddAsync(product, cancellationToken);
    }
}
