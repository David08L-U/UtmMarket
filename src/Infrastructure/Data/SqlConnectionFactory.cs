using Microsoft.Data.SqlClient;
using System.Data;

namespace UtmMarket.Infrastructure.Data;

/// <summary>
/// Factoría de conexiones para SQL Server, optimizada para rendimiento y seguridad.
/// </summary>
/// <param name="connectionString">Cadena de conexión inyectada desde la configuración.</param>
public class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    /// <summary>
    /// Cadena de conexión con validación nativa C# 14.
    /// </summary>
    public string ConnectionString
    {
        get => field;
        private init => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("La cadena de conexión no puede estar vacía.") 
            : value;
    } = connectionString;

    /// <summary>
    /// Crea y abre una conexión a SQL Server de forma asíncrona.
    /// </summary>
    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
