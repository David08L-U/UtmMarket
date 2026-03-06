namespace UtmMarket.Core.Repositories;

/// <summary>
/// Criterios de filtrado para búsquedas avanzadas de productos.
/// Diseñado como un record inmutable para ser compatible con Native AOT.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? OnlyInStock = null
);
