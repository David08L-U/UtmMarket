using System.Linq;

namespace UtmMarket.Core.Entities;

/// <summary>
/// Represents a sale in the UtmMarket domain.
/// </summary>
/// <param name="saleID">The unique identifier for the sale.</param>
/// <param name="folio">The unique folio string for tracking.</param>
public class Sale(int saleID, string folio)
{
    public int SaleID { get; } = saleID;
    
    public string Folio { get; set; } = string.IsNullOrWhiteSpace(folio) 
        ? throw new ArgumentException("Folio cannot be empty.", nameof(folio)) 
        : folio;

    public DateTime SaleDate { get; init; } = DateTime.Now;
    
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Collection of items associated with this sale.
    /// </summary>
    public List<SaleDetail> Details { get; } = [];

    /// <summary>
    /// Dynamic property representing total number of units in the sale.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Dynamic property representing the total amount of the sale.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
