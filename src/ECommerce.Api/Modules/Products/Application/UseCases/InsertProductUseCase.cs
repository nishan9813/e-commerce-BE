using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Modules.Products.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Products.Application.UseCases;

internal sealed class InsertProductUseCase(
    IProductRepository repository,
    ICategoryRepository categories,
    IAuditLog auditLog,
    ProductAudit audit)
    : AbstractInsertUseCase<ProductDetails, Product, Product>(auditLog)
{
    protected override Task ValidateAsync(ProductDetails request, CancellationToken cancellationToken)
    {
        ProductInputNormalizer.Normalize(request);
        return Task.CompletedTask;
    }

    protected override Task<Product> PrepareDataAsync(ProductDetails request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = ProductInputNormalizer.Normalize(request);
        var now = DateTimeOffset.UtcNow;

        return Task.FromResult(new Product(
            Guid.CreateVersion7(),
            normalized.CategoryId,
            normalized.Name,
            normalized.Slug!,
            normalized.Sku,
            normalized.Description,
            normalized.Price,
            normalized.Currency!,
            normalized.StockQuantity,
            normalized.ImageUrl,
            normalized.IsActive,
            now,
            now));
    }

    protected override async Task<(Product Response, AuditChange? Change)> ApplyAsync(
        Product product, CancellationToken cancellationToken)
    {
        await CategorySelectionValidator.EnsureAvailableAsync(categories, product.CategoryId, cancellationToken);
        var created = await repository.CreateAsync(product, cancellationToken);
        return (created, audit.Insert(created));
    }
}
