namespace ECommerce.Api.Modules.Products.Application;

public sealed record ProductDetails(
    Guid CategoryId,
    string Name,
    string? Slug,
    string Sku,
    string? Description,
    decimal Price,
    string? Currency,
    int StockQuantity,
    string? ImageUrl,
    bool IsActive);
