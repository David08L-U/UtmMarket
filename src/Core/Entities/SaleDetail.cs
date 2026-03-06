namespace UtmMarket.Core.Entities;

/// <summary>
/// Represents a detail of a sale, linking a product with its captured price and quantity.
/// </summary>
/// <param name="product">The product being sold.</param>
/// <param name="quantity">The quantity of the product.</param>
public class SaleDetail(Product product, int quantity)
{
    public Product Product { get; } = product ?? throw new ArgumentNullException(nameof(product));
    
    public int Quantity
    {
        get => field;
        set => field = value <= 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be greater than zero.") 
            : value;
    } = quantity;

    /// <summary>
    /// The unit price at the time of sale, initialized from the product's current price.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    /// <summary>
    /// Calculated total for this detail line.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
