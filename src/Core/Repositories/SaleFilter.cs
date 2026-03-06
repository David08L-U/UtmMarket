using UtmMarket.Core.Entities;

namespace UtmMarket.Core.Repositories;

/// <summary>
/// Criteria for advanced searching of sales records.
/// Designed as an immutable record to ensure compatibility with Native AOT and Dapper AOT interceptors.
/// </summary>
/// <param name="startDate">Optional start date for filtering.</param>
/// <param name="endDate">Optional end date for filtering.</param>
/// <param name="status">Filter by specific sale status.</param>
/// <param name="minTotal">Minimum total amount of the sale.</param>
/// <param name="folio">Search by partial or exact folio string.</param>
public record SaleFilter(
    DateTime? startDate = null,
    DateTime? endDate = null,
    SaleStatus? status = null,
    decimal? minTotal = null,
    string? folio = null)
{
    public DateTime? StartDate { get; init; } = startDate;
    
    public DateTime? EndDate 
    { 
        get => field; 
        init => field = (value < StartDate) 
            ? throw new ArgumentException("End date cannot be earlier than start date.") 
            : value; 
    } = endDate;

    public decimal? MinTotal
    {
        get => field;
        init => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(value), "Minimum total cannot be negative.") 
            : value;
    } = minTotal;
}
