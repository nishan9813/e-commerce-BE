using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Modules.Products.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Products.Application.UseCases;

internal sealed class UpdateProductUseCase(
    IProductRepository repository,
    ICategoryRepository categories,
    IAuditLog auditLog,
    ProductAudit audit)
    : AbstractUpdateUseCase<(Guid Id, ProductDetails Details), ProductUpdate, Product?>(auditLog)
{
    protected override Task ValidateAsync(
        (Guid Id, ProductDetails Details) request, CancellationToken cancellationToken)
    {
        ProductInputNormalizer.Normalize(request.Details);
        return Task.CompletedTask;
    }

    protected override Task<ProductUpdate> PrepareDataAsync(
        (Guid Id, ProductDetails Details) request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = ProductInputNormalizer.Normalize(request.Details);
        return Task.FromResult(new ProductUpdate(request.Id, normalized, DateTimeOffset.UtcNow));
    }

    protected override async Task<(Product? Response, AuditChange? Change)> ApplyAsync(
        ProductUpdate update, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(update.Id, cancellationToken);
        if (existing is null)
        {
            return (null, null);
        }

        await CategorySelectionValidator.EnsureAvailableForUpdateAsync(
            categories,
            existing.CategoryId,
            update.Details.CategoryId,
            update.Details.IsActive,
            cancellationToken);

        var (before, after) = await repository.UpdateProductAsync(
            update.Id, update.Details, update.UpdatedAt, cancellationToken);
        return (after, before is null || after is null ? null : audit.Update(before, after));
    }
}

internal sealed record ProductUpdate(Guid Id, ProductDetails Details, DateTimeOffset UpdatedAt);
