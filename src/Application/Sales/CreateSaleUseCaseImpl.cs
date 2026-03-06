using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Sales;

public class CreateSaleUseCaseImpl(ISaleRepository repository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sale);

        if (sale.Details is null || !sale.Details.Any())
            throw new ArgumentException("La venta debe contener al menos un detalle.", nameof(sale));

        if (sale.TotalSale <= 0)
            throw new ArgumentException("El monto total de la venta debe ser mayor a cero.", nameof(sale));

        return await repository.AddAsync(sale, cancellationToken);
    }
}
