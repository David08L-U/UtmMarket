using UtmMarket.Core.Entities;

namespace UtmMarket.Core.Repositories;

/// <summary>
/// Define el contrato para la persistencia y gestión de clientes.
/// Interfaz pura de dominio, aislada de detalles de infraestructura y compatible con Native AOT.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Busca un cliente de forma asíncrona mediante su identificador único (Guid).
    /// </summary>
    /// <param name="id">Identificador único del cliente en el dominio.</param>
    /// <param name="cancellationToken">Token para la cancelación de la operación.</param>
    /// <returns>El cliente encontrado o null si no existe.</returns>
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un cliente de forma asíncrona mediante su correo electrónico.
    /// Útil para validaciones de unicidad o procesos de inicio de sesión.
    /// </summary>
    /// <param name="email">Correo electrónico del cliente.</param>
    /// <param name="cancellationToken">Token para la cancelación de la operación.</param>
    /// <returns>El cliente encontrado o null si no existe.</returns>
    /// <exception cref="ArgumentException">Se lanza si el correo electrónico es nulo o vacío.</exception>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persiste un nuevo cliente en el sistema.
    /// </summary>
    /// <param name="customer">Objeto de dominio 'Customer' a persistir.</param>
    /// <param name="cancellationToken">Token para la cancelación de la operación.</param>
    /// <returns>Una tarea que representa la operación asíncrona.</returns>
    /// <exception cref="ArgumentNullException">Se lanza si el cliente es nulo.</exception>
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todos los clientes registrados que se encuentren activos.
    /// </summary>
    /// <param name="cancellationToken">Token para la cancelación de la operación.</param>
    /// <returns>Una colección de clientes activos.</returns>
    Task<IEnumerable<Customer>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
