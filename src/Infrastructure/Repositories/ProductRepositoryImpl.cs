using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Data;
using UtmMarket.Infrastructure.Mappers;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos optimizada para Native AOT.
/// Utiliza mapeo manual con SqlDataReader para evitar dependencias de reflexión en tiempo de ejecución.
/// </summary>
/// <param name="connectionFactory">Factoría de conexiones de base de datos.</param>
public class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    private const string SelectAllSql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";

    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(SelectAllSql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = $"{SelectAllSql} WHERE ProductoID = @id";
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        const string sql = $"{SelectAllSql} WHERE SKU = @sku";
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@sku", sku);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var sql = SelectAllSql;
        var conditions = new List<string>();
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            conditions.Add("Nombre LIKE @name");
            parameters.Add(new SqlParameter("@name", $"%{filter.Name}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            conditions.Add("SKU = @sku");
            parameters.Add(new SqlParameter("@sku", filter.SKU));
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            conditions.Add("Marca = @brand");
            parameters.Add(new SqlParameter("@brand", filter.Brand));
        }

        if (filter.MinPrice.HasValue)
        {
            conditions.Add("Precio >= @minPrice");
            parameters.Add(new SqlParameter("@minPrice", filter.MinPrice.Value));
        }

        if (filter.MaxPrice.HasValue)
        {
            conditions.Add("Precio <= @maxPrice");
            parameters.Add(new SqlParameter("@maxPrice", filter.MaxPrice.Value));
        }

        if (filter.OnlyInStock == true)
        {
            conditions.Add("Stock > 0");
        }

        if (conditions.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters.ToArray());

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT SCOPE_IDENTITY();";

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        
        var entity = product.ToEntity();
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        // El ID es de solo lectura en el dominio, pero se podría actualizar la entidad si fuera necesario.
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            UPDATE Producto 
            SET Nombre = @nombre, SKU = @sku, Marca = @marca, Precio = @precio, Stock = @stock
            WHERE ProductoID = @id";

        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        
        var entity = product.ToEntity();
        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> UpdateStockAsync(int productId, int newQuantity, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id";
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", productId);
        command.Parameters.AddWithValue("@stock", newQuantity);

        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM Producto WHERE ProductoID = @id";
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    /// <summary>
    /// Mapeo manual de SqlDataReader a ProductoEntity.
    /// Esencial para compatibilidad con Native AOT.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(0),
            reader.GetString(2)
        )
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
