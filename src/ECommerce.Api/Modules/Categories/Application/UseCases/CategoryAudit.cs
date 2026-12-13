using System.Text.Json;
using ECommerce.Api.Modules.Categories.Domain;
using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Modules.Categories.Application.UseCases;

internal sealed class CategoryAudit(AuditRequestContext context)
{
    public AuditChange Insert(Category category) => CreateChange(category.Id, null, category);

    public AuditChange Update(Category before, Category after) => CreateChange(after.Id, before, after);

    public AuditChange Delete(Category category) => CreateChange(category.Id, category, null);

    private AuditChange CreateChange(Guid id, Category? before, Category? after) =>
        new(nameof(Category), id.ToString(), Snapshot(before), Snapshot(after), context.ActorId, context.Resource);

    private static JsonElement? Snapshot(Category? category) => category is null
        ? null
        : JsonSerializer.SerializeToElement(
            new
            {
                category.Name,
                category.Slug,
                category.Description,
                category.ParentId,
                category.ImageUrl,
                category.DisplayOrder,
                category.IsActive
            },
            JsonSerializerOptions.Web);
}
