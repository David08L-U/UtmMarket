using System.Data;

namespace UtmMarket.Infrastructure.Data;

/// <summary>
/// Contrato para la creación segura de conexiones a bases de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y abre una nueva conexión de base de datos.
    /// </summary>
    /// <returns>Instancia de IDbConnection abierta.</returns>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
