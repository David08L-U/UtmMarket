using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

namespace UtmMarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático ultra-eficiente para la entidad Customer.
/// Utiliza métodos de extensión para eliminar el overhead de reflexión y garantizar compatibilidad Native AOT.
/// </summary>
public static class CustomerMapper
{
    /// <summary>
    /// Transforma un modelo de datos de persistencia en una entidad de negocio.
    /// Nota: Realiza una conversión determinista de int a Guid para CustomerId.
    /// </summary>
    public static Customer ToDomain(this CustomerEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Inconsistencia detectada: int (DB) -> Guid (Domain). 
        // Se genera un Guid determinista basado en el entero de la DB.
        byte[] bytes = new byte[16];
        BitConverter.GetBytes(entity.CustomerId).CopyTo(bytes, 0);
        Guid domainId = new Guid(bytes);

        return new Customer(
            domainId,
            entity.FullName,
            entity.Email,
            entity.IsActive
        );
    }

    /// <summary>
    /// Transforma una entidad de negocio en un modelo de datos de persistencia.
    /// Nota: Extrae los primeros 4 bytes del Guid para el int de la DB.
    /// </summary>
    public static CustomerEntity ToEntity(this Customer domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // Conversión de vuelta de Guid a int para persistencia.
        int entityId = BitConverter.ToInt32(domain.CustomerId.ToByteArray(), 0);

        return new CustomerEntity(
            entityId,
            domain.FullName,
            domain.Email,
            domain.IsActive
        );
    }
}
