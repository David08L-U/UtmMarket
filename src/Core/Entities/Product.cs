namespace UtmMarket.Core.Entities;

/// <summary>
/// Represents a product in the UtmMarket domain.
/// </summary>
/// <param name="productID">The unique identifier for the product.</param>
/// <param name="name">The name of the product.</param>
/// <param name="sku">The unique Stock Keeping Unit identifier.</param>
/// <param name="brand">The brand of the product.</param>
/// <param name="price">The initial price of the product.</param>
/// <param name="stock">The initial stock levels.</param>
public class Product(int productID, string name, string sku, string brand, decimal price, int stock)
{
    public int ProductID { get; } = productID;
    public string Name { get; set; } = name;
    public string SKU { get; set; } = sku;
    public string Brand { get; set; } = brand;

    public decimal Price
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "Price cannot be negative.") 
            : value;
    } = price;

    public int Stock
    {
        get => field;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "Stock cannot be negative.") 
            : value;
    } = stock;
}
