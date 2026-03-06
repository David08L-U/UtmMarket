using System.Runtime.InteropServices;
using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Mappers;

/// <summary>
/// Provee extensiones estáticas para el mapeo profundo (Deep Mapping) entre las ventas de dominio y persistencia.
/// Optimizado para Native AOT (Ahead-of-Time) mediante la eliminación total de reflexión.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Transforma una entidad de venta y sus detalles relacionados en un objeto de dominio completo.
    /// </summary>
    /// <param name="entity">La entidad de cabecera de la venta (VentaEntity).</param>
    /// <param name="details">La colección de entidades de detalle asociadas a esta venta.</param>
    /// <param name="products">Diccionario de productos indexado por ID para una búsqueda O(1) rápida.</param>
    /// <returns>Una instancia completa del agregado Sale.</returns>
    /// <exception cref="ArgumentNullException">Si la entidad o las colecciones requeridas son nulas.</exception>
    /// <exception cref="KeyNotFoundException">Si un detalle referencia a un producto que no está en el diccionario.</exception>
    public static Sale ToDomain(
        this VentaEntity entity, 
        IEnumerable<DetalleVentaEntity> details, 
        IReadOnlyDictionary<int, Product> products)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(details);
        ArgumentNullException.ThrowIfNull(products);

        // Construir el agregado Sale usando Primary Constructors
        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)(entity.Estatus - 1) // Ajuste de índice: DB (1-based) -> Enum (0-based)
        };

        // Mapeo eficiente de detalles usando CollectionsMarshal para Spans si fuera List<T>, 
        // pero usaremos foreach optimizado para IEnumerable genérico.
        foreach (var detailEntity in details)
        {
            if (!products.TryGetValue(detailEntity.ProductoID, out var product))
            {
                throw new KeyNotFoundException($"El producto con ID {detailEntity.ProductoID} no fue encontrado para el detalle de venta {detailEntity.DetalleID}.");
            }

            // Crear el Value Object / Entidad hija
            // Nota: UnitPrice se inicializa desde el producto en el constructor de SaleDetail,
            // pero debemos restaurar el precio histórico si difiere del actual.
            var saleDetail = new SaleDetail(product, detailEntity.Cantidad)
            {
                UnitPrice = detailEntity.PrecioUnitario // Sobrescribir con el histórico
            };

            sale.Details.Add(saleDetail);
        }

        return sale;
    }

    /// <summary>
    /// Descompone un agregado de dominio Sale en su representación de persistencia plana (Cabecera + Detalles).
    /// </summary>
    /// <param name="domain">El objeto de dominio Sale.</param>
    /// <returns>Una tupla conteniendo la entidad de cabecera y la lista de entidades de detalle.</returns>
    public static (VentaEntity Header, List<DetalleVentaEntity> Details) ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // 1. Mapear Cabecera
        var header = new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale,
            // Ajuste de índice: Enum (0-based) -> DB (1-based)
            Estatus = (byte)((int)domain.Status + 1)
        };

        // 2. Mapear Detalles
        // Usamos una capacidad inicial conocida para evitar redimensionamientos de la lista interna
        var details = new List<DetalleVentaEntity>(domain.Details.Count);

        foreach (var detail in domain.Details)
        {
            var detailEntity = new DetalleVentaEntity(
                0, // ID es Identity en DB, se ignora al insertar
                domain.SaleID,
                detail.Product.ProductID
            )
            {
                PrecioUnitario = detail.UnitPrice,
                Cantidad = detail.Quantity,
                TotalDetalle = detail.TotalDetail
            };

            details.Add(detailEntity);
        }

        return (header, details);
    }
}
