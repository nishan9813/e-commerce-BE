using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Categories.Application;

namespace ECommerce.Api.Modules.Categories.Api;

public sealed class CategoryRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(120)]
    public string? Slug { get; init; }

    [MaxLength(1000)]
    public string? Description { get; init; }

    public Guid? ParentId { get; init; }

    [MaxLength(500)]
    public string? ImageUrl { get; init; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; init; }

    public bool IsActive { get; init; } = true;

    internal CategoryDetails ToDetails() =>
        new(Name, Slug, Description, ParentId, ImageUrl, DisplayOrder, IsActive);
}
