using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Mappers;

/// <summary>
/// Provee extensiones estáticas para el mapeo bidireccional entre la capa de dominio e infraestructura.
/// Optimizado para Native AOT (Ahead-of-Time) mediante la eliminación total de reflexión.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Convierte una entidad de persistencia (ProductoEntity) al objeto de negocio (Product).
    /// </summary>
    /// <param name="entity">Entidad de base de datos origen.</param>
    /// <returns>Objeto de dominio Product.</returns>
    /// <exception cref="ArgumentNullException">Si la entidad es nula.</exception>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(
            entity.ProductoID,
            entity.Nombre,
            entity.SKU,
            entity.Marca ?? string.Empty,
            entity.Precio,
            entity.Stock
        );
    }

    /// <summary>
    /// Convierte un objeto de dominio (Product) a su representación de persistencia (ProductoEntity).
    /// </summary>
    /// <param name="domain">Objeto de dominio origen.</param>
    /// <returns>Entidad de base de datos ProductoEntity.</returns>
    /// <exception cref="ArgumentNullException">Si el objeto de dominio es nulo.</exception>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new ProductoEntity(domain.ProductID, domain.SKU)
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
