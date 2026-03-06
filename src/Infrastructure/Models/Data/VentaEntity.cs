namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo de la tabla dbo.Venta.
/// Optimizado para Native AOT y sin reflexión.
/// </summary>
public partial class VentaEntity(int ventaID, string folio)
{
    public int VentaID { get; set; } = ventaID;
    
    public string Folio { get; set; } = string.IsNullOrWhiteSpace(folio) 
        ? throw new ArgumentException("El folio es obligatorio.") 
        : folio;

    public DateTime FechaVenta { get; set; } = DateTime.Now;

    public int TotalArticulos { get; set; }

    public decimal TotalVenta
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "El total de la venta no puede ser negativo.") 
            : value;
    }

    /// <summary>
    /// Estatus (TINYINT): 1: Pendiente, 2: Completada, 3: Cancelada
    /// </summary>
    public byte Estatus
    {
        get => field;
        set => field = (value < 1 || value > 3) 
            ? throw new ArgumentOutOfRangeException(nameof(value), "Estatus inválido. Valores permitidos: 1, 2, 3.") 
            : value;
    }
}
