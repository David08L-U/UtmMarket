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
/// Native AOT optimized implementation of the Sale repository.
/// Uses manual SqlDataReader mapping and multi-result sets to avoid N+1 queries and reflection.
/// </summary>
/// <param name="connectionFactory">Factory to create database connections.</param>
public class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    private const string BaseSelectVenta = "SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta";
    private const string BaseSelectDetalle = "SELECT DetalleID, VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle FROM DetalleVenta";
    private const string BaseSelectProducto = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";

    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        
        // Fetch everything to assemble aggregates. For a large dataset, we might want to stream differently, 
        // but for a typical console app, this multi-result approach is efficient.
        const string sql = $"""
            {BaseSelectVenta};
            {BaseSelectDetalle};
            {BaseSelectProducto};
            """;

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        // 1. Load Headers
        var headers = new List<VentaEntity>();
        while (await reader.ReadAsync(cancellationToken))
        {
            headers.Add(MapVenta(reader));
        }

        // 2. Load Details
        await reader.NextResultAsync(cancellationToken);
        var detailsLookup = new Dictionary<int, List<DetalleVentaEntity>>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var detail = MapDetalle(reader);
            if (!detailsLookup.TryGetValue(detail.VentaID, out var list))
            {
                list = [];
                detailsLookup[detail.VentaID] = list;
            }
            list.Add(detail);
        }

        // 3. Load Products (needed for SaleDetail domain objects)
        await reader.NextResultAsync(cancellationToken);
        var products = new Dictionary<int, Product>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var pEntity = MapProducto(reader);
            products[pEntity.ProductoID] = pEntity.ToDomain();
        }

        // 4. Assemble and Yield
        foreach (var header in headers)
        {
            var saleDetails = detailsLookup.GetValueOrDefault(header.VentaID) ?? [];
            yield return header.ToDomain(saleDetails, products);
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        
        const string sql = $"""
            {BaseSelectVenta} WHERE VentaID = @id;
            {BaseSelectDetalle} WHERE VentaID = @id;
            SELECT p.* FROM Producto p INNER JOIN DetalleVenta dv ON p.ProductoID = dv.ProductoID WHERE dv.VentaID = @id;
            """;

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken)) return null;
        var header = MapVenta(reader);

        await reader.NextResultAsync(cancellationToken);
        var details = new List<DetalleVentaEntity>();
        while (await reader.ReadAsync(cancellationToken))
        {
            details.Add(MapDetalle(reader));
        }

        await reader.NextResultAsync(cancellationToken);
        var products = new Dictionary<int, Product>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var pEntity = MapProducto(reader);
            products[pEntity.ProductoID] = pEntity.ToDomain();
        }

        return header.ToDomain(details, products);
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // For simplicity in this implementation, we apply filters to the header query.
        // A production-grade implementation would use more complex joins or temp tables for filtering.
        var whereClauses = new List<string>();
        var parameters = new List<SqlParameter>();

        if (filter.StartDate.HasValue)
        {
            whereClauses.Add("FechaVenta >= @start");
            parameters.Add(new SqlParameter("@start", filter.StartDate.Value));
        }
        if (filter.EndDate.HasValue)
        {
            whereClauses.Add("FechaVenta <= @end");
            parameters.Add(new SqlParameter("@end", filter.EndDate.Value));
        }
        if (filter.status.HasValue)
        {
            whereClauses.Add("Estatus = @status");
            parameters.Add(new SqlParameter("@status", (byte)((int)filter.status.Value + 1)));
        }
        if (filter.MinTotal.HasValue)
        {
            whereClauses.Add("TotalVenta >= @min");
            parameters.Add(new SqlParameter("@min", filter.MinTotal.Value));
        }
        if (!string.IsNullOrWhiteSpace(filter.folio))
        {
            whereClauses.Add("Folio LIKE @folio");
            parameters.Add(new SqlParameter("@folio", $"%{filter.folio}%"));
        }

        string where = whereClauses.Count > 0 ? " WHERE " + string.Join(" AND ", whereClauses) : "";
        
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        
        // We fetch IDs first or use a join to get everything related to the filtered sales
        string sql = $"""
            SELECT VentaID INTO #FilteredSales FROM Venta {where};
            {BaseSelectVenta} WHERE VentaID IN (SELECT VentaID FROM #FilteredSales);
            {BaseSelectDetalle} WHERE VentaID IN (SELECT VentaID FROM #FilteredSales);
            SELECT p.* FROM Producto p WHERE p.ProductoID IN (SELECT ProductoID FROM DetalleVenta WHERE VentaID IN (SELECT VentaID FROM #FilteredSales));
            DROP TABLE #FilteredSales;
            """;

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters.ToArray());
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var headers = new List<VentaEntity>();
        while (await reader.ReadAsync(cancellationToken))
        {
            headers.Add(MapVenta(reader));
        }

        await reader.NextResultAsync(cancellationToken);
        var detailsLookup = new Dictionary<int, List<DetalleVentaEntity>>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var detail = MapDetalle(reader);
            if (!detailsLookup.TryGetValue(detail.VentaID, out var list))
            {
                list = [];
                detailsLookup[detail.VentaID] = list;
            }
            list.Add(detail);
        }

        await reader.NextResultAsync(cancellationToken);
        var products = new Dictionary<int, Product>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var pEntity = MapProducto(reader);
            products[pEntity.ProductoID] = pEntity.ToDomain();
        }

        foreach (var header in headers)
        {
            yield return header.ToDomain(detailsLookup.GetValueOrDefault(header.VentaID) ?? [], products);
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        var (header, details) = sale.ToEntity();
        
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string insertVentaSql = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@folio, @fecha, @totalArt, @totalVenta, @estatus);
                SELECT SCOPE_IDENTITY();";

            using var cmdVenta = new SqlCommand(insertVentaSql, connection, transaction);
            cmdVenta.Parameters.AddWithValue("@folio", header.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", header.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@totalArt", header.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", header.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", header.Estatus);

            var saleId = Convert.ToInt32(await cmdVenta.ExecuteScalarAsync(cancellationToken));

            const string insertDetalleSql = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @prodId, @precio, @cantidad, @totalDetalle)";

            foreach (var detail in details)
            {
                using var cmdDetalle = new SqlCommand(insertDetalleSql, connection, transaction);
                cmdDetalle.Parameters.AddWithValue("@ventaId", saleId);
                cmdDetalle.Parameters.AddWithValue("@prodId", detail.ProductoID);
                cmdDetalle.Parameters.AddWithValue("@precio", detail.PrecioUnitario);
                cmdDetalle.Parameters.AddWithValue("@cantidad", detail.Cantidad);
                cmdDetalle.Parameters.AddWithValue("@totalDetalle", detail.TotalDetalle);
                await cmdDetalle.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Re-fetch to return the fully populated domain object with IDs
            return (await GetByIdAsync(saleId, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        var (header, details) = sale.ToEntity();
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string updateVentaSql = @"
                UPDATE Venta SET Folio = @folio, Estatus = @estatus, TotalArticulos = @totalArt, TotalVenta = @totalVenta 
                WHERE VentaID = @id";

            using var cmdVenta = new SqlCommand(updateVentaSql, connection, transaction);
            cmdVenta.Parameters.AddWithValue("@id", header.VentaID);
            cmdVenta.Parameters.AddWithValue("@folio", header.Folio);
            cmdVenta.Parameters.AddWithValue("@estatus", header.Estatus);
            cmdVenta.Parameters.AddWithValue("@totalArt", header.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", header.TotalVenta);
            await cmdVenta.ExecuteNonQueryAsync(cancellationToken);

            // Simple update strategy: delete and re-insert details
            const string deleteDetailsSql = "DELETE FROM DetalleVenta WHERE VentaID = @id";
            using var cmdDelete = new SqlCommand(deleteDetailsSql, connection, transaction);
            cmdDelete.Parameters.AddWithValue("@id", header.VentaID);
            await cmdDelete.ExecuteNonQueryAsync(cancellationToken);

            const string insertDetalleSql = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @prodId, @precio, @cantidad, @totalDetalle)";

            foreach (var detail in details)
            {
                using var cmdDetalle = new SqlCommand(insertDetalleSql, connection, transaction);
                cmdDetalle.Parameters.AddWithValue("@ventaId", header.VentaID);
                cmdDetalle.Parameters.AddWithValue("@prodId", detail.ProductoID);
                cmdDetalle.Parameters.AddWithValue("@precio", detail.PrecioUnitario);
                cmdDetalle.Parameters.AddWithValue("@cantidad", detail.Cantidad);
                cmdDetalle.Parameters.AddWithValue("@totalDetalle", detail.TotalDetalle);
                await cmdDetalle.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> ExistsByFolioAsync(string folio, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "SELECT COUNT(1) FROM Venta WHERE Folio = @folio";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@folio", folio);
        var count = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
        return count > 0;
    }

    private static VentaEntity MapVenta(SqlDataReader reader)
    {
        return new VentaEntity(reader.GetInt32(0), reader.GetString(1))
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
    }

    private static DetalleVentaEntity MapDetalle(SqlDataReader reader)
    {
        return new DetalleVentaEntity(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2))
        {
            PrecioUnitario = reader.GetDecimal(3),
            Cantidad = reader.GetInt32(4),
            TotalDetalle = reader.GetDecimal(5)
        };
    }

    private static ProductoEntity MapProducto(SqlDataReader reader)
    {
        return new ProductoEntity(reader.GetInt32(0), reader.GetString(2))
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
