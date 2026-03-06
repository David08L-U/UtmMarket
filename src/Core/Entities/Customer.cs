using System.Diagnostics.CodeAnalysis;

namespace UtmMarket.Core.Entities;

/// <summary>
/// Representa a un cliente del sistema UTM Market.
/// Entidad pura de dominio diseñada para compatibilidad Native AOT y alto rendimiento.
/// </summary>
public class Customer(Guid customerId, string fullName, string email, bool isActive = true)
{
    /// <summary>
    /// Identificador único del cliente (Primary Key).
    /// </summary>
    public Guid CustomerId { get; init; } = customerId;

    /// <summary>
    /// Nombre completo del cliente.
    /// </summary>
    public string FullName { get; set; } = fullName;

    /// <summary>
    /// Correo electrónico validado por lógica de negocio.
    /// Utiliza 'field' de C# 14 para validación interna sin backing fields explícitos.
    /// </summary>
    public string Email
    {
        get => field ?? string.Empty;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            {
                throw new ArgumentException("El formato del correo electrónico es inválido.", nameof(Email));
            }
            field = value;
        }
    } = email;

    /// <summary>
    /// Indica si el cliente se encuentra activo en el sistema.
    /// </summary>
    public bool IsActive { get; set; } = isActive;

    /// <summary>
    /// Representación textual abreviada del cliente.
    /// </summary>
    public override string ToString() => $"[{CustomerId}] {FullName} <{Email}> ({(IsActive ? "Activo" : "Inactivo")})";
}
