using ECommerce.Api.Modules.Products.Application.UseCases;
using ECommerce.Api.Modules.Products.Domain;

namespace ECommerce.Api.Modules.Products.Application;

internal sealed class ProductService(
    IProductRepository repository,
    InsertProductUseCase insert,
    UpdateProductUseCase update,
    DeleteProductUseCase delete) : IProductService
{
    public async Task<ProductResult> CreateAsync(ProductDetails request, CancellationToken cancellationToken) =>
        ToResult(await insert.ExecuteAsync(request, cancellationToken));

    public async Task<ProductResult?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToResult(product);
    }

    public async Task<ProductResult?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var product = await repository.GetBySlugAsync(slug.Trim().ToLowerInvariant(), cancellationToken);
        return product is null ? null : ToResult(product);
    }

    public Task<IReadOnlyList<ProductResult>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        ListAsync(offset, limit, categoryId: null, isActive: null, search: null, cancellationToken);

    public async Task<IReadOnlyList<ProductResult>> ListAsync(
        int offset,
        int limit,
        Guid? categoryId,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken)
    {
        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var products = await repository.ListAsync(offset, limit, categoryId, isActive, normalizedSearch, cancellationToken);
        return products.Select(ToResult).ToArray();
    }

    public Task<PublicProductResult?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken) =>
        repository.GetPublicByIdAsync(id, cancellationToken);

    public Task<PublicProductResult?> GetPublicBySlugAsync(string slug, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(slug)
            ? Task.FromResult<PublicProductResult?>(null)
            : repository.GetPublicBySlugAsync(slug.Trim().ToLowerInvariant(), cancellationToken);

    public Task<IReadOnlyList<PublicProductResult>> ListPublicAsync(
        int offset,
        int limit,
        Guid? categoryId,
        string? search,
        CancellationToken cancellationToken)
    {
        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        return repository.ListPublicAsync(offset, limit, categoryId, normalizedSearch, cancellationToken);
    }

    public async Task<ProductResult?> UpdateAsync(
        Guid id, ProductDetails request, CancellationToken cancellationToken)
    {
        var product = await update.ExecuteAsync((id, request), cancellationToken);
        return product is null ? null : ToResult(product);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        delete.ExecuteAsync(id, cancellationToken);

    private static ProductResult ToResult(Product product) =>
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
