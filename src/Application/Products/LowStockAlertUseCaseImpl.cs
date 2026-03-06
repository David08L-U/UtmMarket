using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Products;

/// <summary>
/// Implementación concreta del caso de uso para alertas de bajo inventario.
/// Utiliza streaming asíncrono para procesar grandes catálogos con bajo consumo de memoria.
/// </summary>
/// <param name="repository">Repositorio de productos inyectado mediante Primary Constructor.</param>
public class LowStockAlertUseCaseImpl(IProductRepository repository) : ILowStockAlertUseCase
{
    /// <summary>
    /// Filtra y devuelve productos cuyas existencias son menores o iguales al umbral.
    /// Emplea 'yield return' sobre un flujo asíncrono para mantener la eficiencia.
    /// </summary>
    public async IAsyncEnumerable<Product> ExecuteAsync(
        int threshold, 
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Consumo eficiente del repositorio mediante streaming
        await foreach (var product in repository.GetAllAsync(cancellationToken))
        {
            // Aplicación de la regla de negocio de inventario crítico
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
