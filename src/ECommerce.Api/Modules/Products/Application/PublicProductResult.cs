namespace ECommerce.Api.Modules.Products.Application;

public sealed record PublicProductResult(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string CategorySlug,
    string Name,
    string Slug,
    string Sku,
    string? Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    bool InStock,
    string? ImageUrl);
