using ECommerce.Api.Modules.Products.Application;
using ECommerce.Api.Modules.Products.Domain;

namespace ECommerce.Api.Modules.Products.Persistence;

internal sealed class PreviewProductRepository : IProductRepository
{
    public Task<Product> CreateAsync(Product entity, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(entity);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<Product?>(null);
    }

    public Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<Product?>(null);
    }

    public Task<IReadOnlyList<Product>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        ListAsync(offset, limit, categoryId: null, isActive: null, search: null, cancellationToken);

    public Task<IReadOnlyList<Product>> ListAsync(
        int offset,
        int limit,
        Guid? categoryId,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Product>>([]);
    }

    public Task<PublicProductResult?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<PublicProductResult?>(null);
    }

    public Task<PublicProductResult?> GetPublicBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<PublicProductResult?>(null);
    }

    public Task<IReadOnlyList<PublicProductResult>> ListPublicAsync(
        int offset,
        int limit,
        Guid? categoryId,
        string? search,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<PublicProductResult>>([]);
    }

    public Task<Product?> UpdateAsync(Product entity, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<Product?>(entity);
    }

    public async Task<(Product? Before, Product? After)> UpdateProductAsync(
        Guid id, ProductDetails details, DateTimeOffset updatedAt, CancellationToken cancellationToken)
    {
        var updated = new Product(
            id,
            details.CategoryId,
            details.Name,
            details.Slug!,
            details.Sku,
            details.Description,
            details.Price,
            details.Currency!,
            details.StockQuantity,
            details.ImageUrl,
            details.IsActive,
            updatedAt,
            updatedAt);
        return (null, await UpdateAsync(updated, cancellationToken));
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
