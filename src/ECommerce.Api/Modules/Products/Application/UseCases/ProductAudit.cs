using System.Text.Json;
using ECommerce.Api.Modules.Products.Domain;
using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Modules.Products.Application.UseCases;

internal sealed class ProductAudit(AuditRequestContext context)
{
    public AuditChange Insert(Product product) => CreateChange(product.Id, null, product);

    public AuditChange Update(Product before, Product after) => CreateChange(after.Id, before, after);

    public AuditChange Delete(Product product) => CreateChange(product.Id, product, null);

    private AuditChange CreateChange(Guid id, Product? before, Product? after) =>
        new(nameof(Product), id.ToString(), Snapshot(before), Snapshot(after), context.ActorId, context.Resource);

    private static JsonElement? Snapshot(Product? product) => product is null
        ? null
        : JsonSerializer.SerializeToElement(
            new
            {
                product.CategoryId,
                product.Name,
                product.Slug,
                product.Sku,
                product.Description,
                product.Price,
                product.Currency,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive
            },
            JsonSerializerOptions.Web);
}
