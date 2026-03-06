using UtmMarket.Core.Entities;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de búsqueda de clientes por email.
/// </summary>
public interface IFetchCustomerByEmailUseCase
{
    /// <summary>
    /// Busca un cliente activo por su dirección de correo electrónico.
    /// </summary>
    Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default);
}
