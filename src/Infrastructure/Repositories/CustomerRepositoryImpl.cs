using System.Data;
using Microsoft.Data.SqlClient;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Data;
using UtmMarket.Infrastructure.Mappers;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Repositories;

/// <summary>
/// Implementación concreta de ICustomerRepository optimizada para Native AOT.
/// Utiliza SqlCommand y SqlDataReader para mapeo manual sin reflexión.
/// </summary>
public class CustomerRepositoryImpl(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Conversión inversa para la base de datos (Guid -> int)
        int entityId = BitConverter.ToInt32(id.ToByteArray(), 0);

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT CustomerId, FullName, Email, IsActive FROM dbo.Customers WHERE CustomerId = @Id", connection);
        command.Parameters.AddWithValue("@Id", entityId);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT CustomerId, FullName, Email, IsActive FROM dbo.Customers WHERE Email = @Email", connection);
        command.Parameters.AddWithValue("@Email", email);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customer);

        var entity = customer.ToEntity();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(
            "INSERT INTO dbo.Customers (FullName, Email, IsActive) VALUES (@FullName, @Email, @IsActive)", 
            connection);

        command.Parameters.AddWithValue("@FullName", entity.FullName);
        command.Parameters.AddWithValue("@Email", entity.Email);
        command.Parameters.AddWithValue("@IsActive", entity.IsActive);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IEnumerable<Customer>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        var customers = new List<Customer>();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand("SELECT CustomerId, FullName, Email, IsActive FROM dbo.Customers WHERE IsActive = 1", connection);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            customers.Add(MapToEntity(reader).ToDomain());
        }

        return customers;
    }

    /// <summary>
    /// Mapeo manual ultra-rápido desde SqlDataReader a CustomerEntity.
    /// Evita PlatformNotSupportedException en Native AOT.
    /// </summary>
    private static CustomerEntity MapToEntity(SqlDataReader reader)
    {
        return new CustomerEntity(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetBoolean(3)
        );
    }
}
