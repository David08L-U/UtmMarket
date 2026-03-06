using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Sales;

public class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task ExecuteAsync(int saleId, SaleStatus status, CancellationToken cancellationToken = default)
    {
        if (saleId <= 0)
            throw new ArgumentException("El ID de la venta debe ser mayor a cero.", nameof(saleId));

        var sale = await repository.GetByIdAsync(saleId, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"No se encontró la venta con ID: {saleId}");

        sale.Status = status;
        await repository.UpdateAsync(sale, cancellationToken);
    }
}
