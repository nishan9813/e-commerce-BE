using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Modules.Categories.Domain;

namespace ECommerce.Api.Modules.Categories.Persistence;

internal sealed class PreviewCategoryRepository : ICategoryRepository
{
    public Task<Category> CreateAsync(Category entity, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(entity);
    }

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<Category?>(null);
    }

    public Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<Category?>(null);
    }

    public Task<IReadOnlyList<Category>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        ListAsync(offset, limit, parentId: null, isActive: null, rootOnly: false, cancellationToken);

    public Task<IReadOnlyList<Category>> ListAsync(
        int offset,
        int limit,
        Guid? parentId,
        bool? isActive,
        bool rootOnly,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Category>>([]);
    }

    public Task<Category?> UpdateAsync(Category entity, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<Category?>(entity);
    }

    public async Task<(Category? Before, Category? After)> UpdateCategoryAsync(
        Guid id, CategoryDetails details, DateTimeOffset updatedAt, CancellationToken cancellationToken)
    {
        var updated = new Category(
            id,
            details.Name,
            details.Slug!,
            details.Description,
            details.ParentId,
            details.ImageUrl,
            details.DisplayOrder,
            details.IsActive,
            updatedAt,
            updatedAt);
        return (null, await UpdateAsync(updated, cancellationToken));
    }

    public Task<bool> WouldCreateCycleAsync(Guid categoryId, Guid parentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(categoryId == parentId);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
