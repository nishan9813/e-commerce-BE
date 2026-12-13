using ECommerce.Api.Modules.Products.Application;

namespace ECommerce.Api.Modules.Products.Api;

public sealed record ProductResponse(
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
    DateTimeOffset UpdatedAt)
{
    internal static ProductResponse FromResult(ProductResult product) =>
        new(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Slug,
            product.Sku,
            product.Description,
            product.Price,
            product.Currency,
            product.StockQuantity,
            product.ImageUrl,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt);
}
