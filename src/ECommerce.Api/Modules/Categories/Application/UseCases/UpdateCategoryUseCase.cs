using ECommerce.Api.Modules.Categories.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Errors;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Categories.Application.UseCases;

internal sealed class UpdateCategoryUseCase(
    ICategoryRepository repository, IAuditLog auditLog, CategoryAudit audit)
    : AbstractUpdateUseCase<(Guid Id, CategoryDetails Details), CategoryUpdate, Category?>(auditLog)
{
    protected override Task ValidateAsync(
        (Guid Id, CategoryDetails Details) request, CancellationToken cancellationToken)
    {
        CategoryInputNormalizer.Normalize(request.Details);
        if (request.Details.ParentId == request.Id)
        {
            throw new AppException("A category cannot be its own parent.");
        }

        return Task.CompletedTask;
    }

    protected override Task<CategoryUpdate> PrepareDataAsync(
        (Guid Id, CategoryDetails Details) request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = CategoryInputNormalizer.Normalize(request.Details);
        return Task.FromResult(new CategoryUpdate(request.Id, normalized, DateTimeOffset.UtcNow));
    }

    protected override async Task<(Category? Response, AuditChange? Change)> ApplyAsync(
        CategoryUpdate update, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(update.Id, cancellationToken);
        if (existing is null)
        {
            return (null, null);
        }

        if (update.Details.ParentId is { } parentId)
        {
            if (await repository.GetByIdAsync(parentId, cancellationToken) is null)
            {
                throw new AppException("Parent category was not found.");
            }

            if (await repository.WouldCreateCycleAsync(update.Id, parentId, cancellationToken))
            {
                throw new AppException("Category cannot be moved under its own descendant.");
            }
        }

        var (before, after) = await repository.UpdateCategoryAsync(
            update.Id, update.Details, update.UpdatedAt, cancellationToken);
        return (after, before is null || after is null ? null : audit.Update(before, after));
    }
}

internal sealed record CategoryUpdate(Guid Id, CategoryDetails Details, DateTimeOffset UpdatedAt);
