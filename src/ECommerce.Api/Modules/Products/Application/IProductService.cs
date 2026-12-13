using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Products.Application;

public interface IProductService : ICrudService<Guid, ProductDetails, ProductDetails, ProductResult>
{
    Task<ProductResult?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductResult>> ListAsync(
        int offset,
        int limit,
        Guid? categoryId,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken);
}
