using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de registro de nuevos clientes.
/// </summary>
public interface ICreateCustomerUseCase
{
    /// <summary>
    /// Ejecuta el registro de un nuevo cliente tras validar sus reglas de negocio.
    /// </summary>
    Task ExecuteAsync(Customer customer, CancellationToken cancellationToken = default);
}
