using ECommerce.Api.Modules.Products.Application;

namespace ECommerce.Api.Modules.Products.Api;

public sealed record PublicProductResponse(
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
    string? ImageUrl)
{
    internal static PublicProductResponse FromResult(PublicProductResult product) =>
        new(
            product.Id,
            product.CategoryId,
            product.CategoryName,
            product.CategorySlug,
            product.Name,
            product.Slug,
            product.Sku,
            product.Description,
            product.Price,
            product.Currency,
            product.StockQuantity,
            product.InStock,
            product.ImageUrl);
}
