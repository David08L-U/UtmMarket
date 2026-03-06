using System.Diagnostics.CodeAnalysis;

namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Modelo de datos parcial para la tabla dbo.Customers.
/// Diseñado para máxima compatibilidad con Native AOT y alto rendimiento en .NET 10.
/// </summary>
public partial class CustomerEntity(int customerId, string fullName, string email, bool isActive = true)
{
    /// <summary>
    /// Clave Primaria (INT PK) en la base de datos SQL Server.
    /// </summary>
    public int CustomerId { get; init; } = customerId;

    /// <summary>
    /// Corresponde a NVARCHAR(150) - Nombre completo del cliente.
    /// </summary>
    public string FullName
    {
        get => field ?? string.Empty;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 150)
            {
                throw new ArgumentException("El nombre completo es obligatorio y no debe exceder los 150 caracteres.", nameof(FullName));
            }
            field = value;
        }
    } = fullName;

    /// <summary>
    /// Corresponde a NVARCHAR(150) UNIQUE - Correo electrónico validado.
    /// </summary>
    public string Email
    {
        get => field ?? string.Empty;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@') || value.Length > 150)
            {
                throw new ArgumentException("El formato del correo electrónico es inválido o excede los 150 caracteres.", nameof(Email));
            }
            field = value;
        }
    } = email;

    /// <summary>
    /// Corresponde a BIT en SQL Server - Estado de actividad del registro.
    /// </summary>
    public bool IsActive { get; set; } = isActive;
}
