using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Products;

public class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public async Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El ID del producto debe ser mayor a cero.", nameof(id));

        return await repository.GetByIdAsync(id, cancellationToken);
    }
}
