using ECommerce.Api.Modules.Categories.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Categories.Application;

public interface ICategoryRepository : ICrudRepository<Category, Guid>
{
    Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<Category>> ListAsync(
        int offset,
        int limit,
        Guid? parentId,
        bool? isActive,
        bool rootOnly,
        CancellationToken cancellationToken);

    Task<(Category? Before, Category? After)> UpdateCategoryAsync(
        Guid id, CategoryDetails details, DateTimeOffset updatedAt, CancellationToken cancellationToken);

    Task<bool> WouldCreateCycleAsync(Guid categoryId, Guid parentId, CancellationToken cancellationToken);
}
