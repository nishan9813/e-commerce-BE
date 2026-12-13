using ECommerce.Api.Modules.Categories.Application.UseCases;
using ECommerce.Api.Modules.Categories.Domain;

namespace ECommerce.Api.Modules.Categories.Application;

internal sealed class CategoryService(
    ICategoryRepository repository,
    InsertCategoryUseCase insert,
    UpdateCategoryUseCase update,
    DeleteCategoryUseCase delete) : ICategoryService
{
    public async Task<CategoryResult> CreateAsync(CategoryDetails request, CancellationToken cancellationToken) =>
        ToResult(await insert.ExecuteAsync(request, cancellationToken));

    public async Task<CategoryResult?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        return category is null ? null : ToResult(category);
    }

    public async Task<CategoryResult?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var category = await repository.GetBySlugAsync(slug.Trim().ToLowerInvariant(), cancellationToken);
        return category is null ? null : ToResult(category);
    }

    public Task<IReadOnlyList<CategoryResult>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        ListAsync(offset, limit, parentId: null, isActive: null, rootOnly: false, cancellationToken);

    public async Task<IReadOnlyList<CategoryResult>> ListAsync(
        int offset,
        int limit,
        Guid? parentId,
        bool? isActive,
        bool rootOnly,
        CancellationToken cancellationToken)
    {
        var categories = await repository.ListAsync(offset, limit, parentId, isActive, rootOnly, cancellationToken);
        return categories.Select(ToResult).ToArray();
    }

    public async Task<CategoryResult?> UpdateAsync(
        Guid id, CategoryDetails request, CancellationToken cancellationToken)
    {
        var category = await update.ExecuteAsync((id, request), cancellationToken);
        return category is null ? null : ToResult(category);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        delete.ExecuteAsync(id, cancellationToken);

    private static CategoryResult ToResult(Category category) =>
        new(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.ParentId,
            category.ImageUrl,
            category.DisplayOrder,
            category.IsActive,
            category.CreatedAt,
            category.UpdatedAt);
}
