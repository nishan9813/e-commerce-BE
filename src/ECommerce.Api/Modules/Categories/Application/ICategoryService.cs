using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Categories.Application;

public interface ICategoryService : ICrudService<Guid, CategoryDetails, CategoryDetails, CategoryResult>
{
    Task<CategoryResult?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryResult>> ListAsync(
        int offset,
        int limit,
        Guid? parentId,
        bool? isActive,
        bool rootOnly,
        CancellationToken cancellationToken);
}
