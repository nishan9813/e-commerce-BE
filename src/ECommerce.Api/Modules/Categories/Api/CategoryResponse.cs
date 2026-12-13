using ECommerce.Api.Modules.Categories.Application;

namespace ECommerce.Api.Modules.Categories.Api;

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    Guid? ParentId,
    string? ImageUrl,
    int DisplayOrder,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    internal static CategoryResponse FromResult(CategoryResult category) =>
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
