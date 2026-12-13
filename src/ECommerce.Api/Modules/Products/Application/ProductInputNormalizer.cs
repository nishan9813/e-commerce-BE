using System.Text.RegularExpressions;
using ECommerce.Api.Shared.Errors;
using ECommerce.Api.Shared.Validation;

namespace ECommerce.Api.Modules.Products.Application;

internal static partial class ProductInputNormalizer
{
    private const int MaxNameLength = 150;
    private const int MaxSlugLength = 180;
    private const int MaxSkuLength = 64;
    private const int MaxDescriptionLength = 2000;
    private const int MaxImageUrlLength = 500;
    private const decimal MaxPrice = 9_999_999_999.99m;
    private const string DefaultCurrency = "USD";

    public static ProductDetails Normalize(ProductDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);

        if (details.CategoryId == Guid.Empty)
        {
            throw new AppException("Category ID is required.");
        }

        var name = TextInputNormalizer.NormalizeRequiredText(details.Name, "Product name", MaxNameLength);
        var slug = TextInputNormalizer.NormalizeSlug(details.Slug, name, MaxSlugLength);
        var sku = NormalizeSku(details.Sku);
        var description = TextInputNormalizer.NormalizeOptionalText(
            details.Description, "Description", MaxDescriptionLength);
        var price = NormalizePrice(details.Price);
        var currency = NormalizeCurrency(details.Currency);

        if (details.StockQuantity < 0)
        {
            throw new AppException("Stock quantity must be 0 or greater.");
        }

        var imageUrl = TextInputNormalizer.NormalizeImageUrl(details.ImageUrl, MaxImageUrlLength);

        return new ProductDetails(
            details.CategoryId,
            name,
            slug,
            sku,
            description,
            price,
            currency,
            details.StockQuantity,
            imageUrl,
            details.IsActive);
    }

    private static string NormalizeSku(string? rawSku)
    {
        var sku = TextInputNormalizer.NormalizeRequiredText(rawSku, "SKU", MaxSkuLength);
        if (sku.Any(char.IsWhiteSpace))
        {
            throw new AppException("SKU must not contain whitespace.");
        }

        return sku;
    }

    private static decimal NormalizePrice(decimal price)
    {
        if (price < 0 || price > MaxPrice || decimal.Round(price, 2) != price)
        {
            throw new AppException($"Price must be between 0 and {MaxPrice:0.00} with at most 2 decimal places.");
        }

        return price;
    }

    private static string NormalizeCurrency(string? rawCurrency)
    {
        if (string.IsNullOrWhiteSpace(rawCurrency))
        {
            return DefaultCurrency;
        }

        var currency = rawCurrency.Trim().ToUpperInvariant();
        if (!CurrencyRegex().IsMatch(currency))
        {
            throw new AppException("Currency must be a 3-letter ISO currency code (e.g. USD).");
        }

        return currency;
    }

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex CurrencyRegex();
}
