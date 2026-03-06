namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo de la tabla dbo.DetalleVenta.
/// Optimizado para Native AOT y sin reflexión.
/// </summary>
public partial class DetalleVentaEntity(int detalleID, int ventaID, int productoID)
{
    public int DetalleID { get; set; } = detalleID;
    
    public int VentaID { get; set; } = ventaID;
    
    public int ProductoID { get; set; } = productoID;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "El precio unitario no puede ser negativo.") 
            : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value <= 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "La cantidad debe ser mayor a cero.") 
            : value;
    }

    public decimal TotalDetalle { get; set; }
}
