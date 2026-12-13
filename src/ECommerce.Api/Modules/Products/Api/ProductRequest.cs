using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Products.Application;

namespace ECommerce.Api.Modules.Products.Api;

public sealed class ProductRequest
{
    [Required]
    public Guid CategoryId { get; init; }

    [Required, MaxLength(150)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(180)]
    public string? Slug { get; init; }

    [Required, MaxLength(64)]
    public string Sku { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal Price { get; init; }

    [StringLength(3, MinimumLength = 3)]
    public string? Currency { get; init; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; init; }

    [MaxLength(500)]
    public string? ImageUrl { get; init; }

    public bool IsActive { get; init; } = true;

    internal ProductDetails ToDetails() =>
        new(CategoryId, Name, Slug, Sku, Description, Price, Currency, StockQuantity, ImageUrl, IsActive);
}
