namespace ECommerce.Api.Modules.Products.Domain;

public sealed record Product(
    Guid Id,
    Guid CategoryId,
    string Name,
    string Slug,
    string Sku,
    string? Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    string? ImageUrl,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
