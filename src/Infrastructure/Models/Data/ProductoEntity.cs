namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo de la tabla dbo.Producto.
/// Optimizado para Native AOT y sin reflexión.
/// </summary>
public partial class ProductoEntity(int productoID, string sku)
{
    public int ProductoID { get; set; } = productoID;
    
    public string SKU { get; set; } = string.IsNullOrWhiteSpace(sku) 
        ? throw new ArgumentException("El SKU es obligatorio.") 
        : sku;

    public string Nombre { get; set; } = string.Empty;
    
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "El precio no puede ser negativo.") 
            : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "El stock no puede ser negativo.") 
            : value;
    }
}
