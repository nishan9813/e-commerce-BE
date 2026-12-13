namespace ECommerce.Api.Modules.Categories.Application;

public sealed record CategoryDetails(
    string Name,
    string? Slug,
    string? Description,
    Guid? ParentId,
    string? ImageUrl,
    int DisplayOrder,
    bool IsActive);
