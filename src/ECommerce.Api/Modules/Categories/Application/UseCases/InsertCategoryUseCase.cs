using ECommerce.Api.Modules.Categories.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Errors;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Categories.Application.UseCases;

internal sealed class InsertCategoryUseCase(
    ICategoryRepository repository, IAuditLog auditLog, CategoryAudit audit)
    : AbstractInsertUseCase<CategoryDetails, Category, Category>(auditLog)
{
    protected override Task ValidateAsync(CategoryDetails request, CancellationToken cancellationToken)
    {
        CategoryInputNormalizer.Normalize(request);
        return Task.CompletedTask;
    }

    protected override Task<Category> PrepareDataAsync(CategoryDetails request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = CategoryInputNormalizer.Normalize(request);
        var now = DateTimeOffset.UtcNow;

        return Task.FromResult(new Category(
            Guid.CreateVersion7(),
            normalized.Name,
            normalized.Slug!,
            normalized.Description,
            normalized.ParentId,
            normalized.ImageUrl,
            normalized.DisplayOrder,
            normalized.IsActive,
            now,
            now));
    }

    protected override async Task<(Category Response, AuditChange? Change)> ApplyAsync(
        Category category, CancellationToken cancellationToken)
    {
        if (category.ParentId is { } parentId &&
            await repository.GetByIdAsync(parentId, cancellationToken) is null)
        {
            throw new AppException("Parent category was not found.");
        }

        var created = await repository.CreateAsync(category, cancellationToken);
        return (created, audit.Insert(created));
    }
}
