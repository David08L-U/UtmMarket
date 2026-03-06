using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Define el contrato para el sistema de alertas de inventario crítico.
/// Proporciona un flujo asíncrono de productos cuyo stock está por debajo de un umbral definido.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Identifica y devuelve productos con existencias menores o iguales al umbral especificado.
    /// Utiliza IAsyncEnumerable para optimizar la memoria durante el streaming de datos.
    /// </summary>
    /// <param name="threshold">El nivel de stock mínimo para disparar la alerta.</param>
    /// <param name="cancellationToken">Token para la cancelación de la operación asíncrona.</param>
    /// <returns>Una secuencia asíncrona de productos en estado crítico de inventario.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken cancellationToken = default);
}
