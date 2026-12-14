using ECommerce.Api.Modules.Products.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Products.Application;

public interface IProductRepository : ICrudRepository<Product, Guid>
{
    Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> ListAsync(
        int offset,
        int limit,
        Guid? categoryId,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken);

    Task<(Product? Before, Product? After)> UpdateProductAsync(
        Guid id, ProductDetails details, DateTimeOffset updatedAt, CancellationToken cancellationToken);

    Task<PublicProductResult?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PublicProductResult?> GetPublicBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<PublicProductResult>> ListPublicAsync(
        int offset,
        int limit,
        Guid? categoryId,
        string? search,
        CancellationToken cancellationToken);
}
