using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UtmMarket.Core.Entities;

namespace UtmMarket.Core.Repositories;

/// <summary>
/// Define el contrato puro de dominio para la gestión y persistencia de productos.
/// Todas las operaciones son agnósticas a la infraestructura y compatibles con Native AOT.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// Ideal para optimizar el uso de memoria en consultas masivas en aplicaciones de consola.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación opcional.</param>
    /// <returns>Flujo asíncrono de objetos de dominio Product.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un producto por su identificador único de base de datos.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El producto si existe, o null en caso contrario.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un producto por su código único de referencia SKU.
    /// </summary>
    /// <param name="sku">SKU del producto.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El producto si existe, o null en caso contrario.</returns>
    Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una búsqueda avanzada de productos basada en criterios de filtrado.
    /// Evita el uso de expresiones dinámicas para garantizar compatibilidad con Native AOT.
    /// </summary>
    /// <param name="filter">Objeto de criterios de búsqueda.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos que coinciden con el filtro.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra un nuevo producto en el catálogo persistente.
    /// </summary>
    /// <param name="product">Objeto de dominio Product a persistir.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Tarea que representa la operación asíncrona.</returns>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información comercial de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio Product con los cambios.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Tarea que representa la operación asíncrona.</returns>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una actualización atómica parcial del stock de un producto.
    /// Diseñado para operaciones rápidas de inventario.
    /// </summary>
    /// <param name="productId">ID del producto.</param>
    /// <param name="newQuantity">Nueva cantidad total en inventario.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si la actualización fue exitosa; falso en caso contrario.</returns>
    Task<bool> UpdateStockAsync(int productId, int newQuantity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un producto de forma lógica o física según la política de negocio.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Verdadero si se eliminó; falso en caso contrario.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
