using System.Text.RegularExpressions;
using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Categories.Application;

internal static partial class CategoryInputNormalizer
{
    private const int MaxNameLength = 100;
    private const int MaxSlugLength = 120;
    private const int MaxDescriptionLength = 1000;
    private const int MaxImageUrlLength = 500;

    public static CategoryDetails Normalize(CategoryDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);

        if (string.IsNullOrWhiteSpace(details.Name))
        {
            throw new AppException("Category name is required.");
        }

        var name = details.Name.Trim();
        if (name.Length > MaxNameLength)
        {
            throw new AppException($"Category name must not exceed {MaxNameLength} characters.");
        }

        var slug = NormalizeSlug(details.Slug, name);
        var description = NormalizeDescription(details.Description);
        var imageUrl = NormalizeImageUrl(details.ImageUrl);

        if (details.DisplayOrder < 0)
        {
            throw new AppException("Display order must be 0 or greater.");
        }

        return new CategoryDetails(name, slug, description, details.ParentId, imageUrl, details.DisplayOrder, details.IsActive);
    }

    public static string NormalizeLookupSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new AppException("Category slug is required.");
        }

        var normalized = slug.Trim().ToLowerInvariant();
        if (normalized.Length > MaxSlugLength || !ValidSlugRegex().IsMatch(normalized))
        {
            throw new AppException("Slug must contain only lowercase letters, numbers, and single hyphens.");
        }

        return normalized;
    }

    private static string NormalizeSlug(string? rawSlug, string name)
    {
        if (!string.IsNullOrWhiteSpace(rawSlug))
        {
            return NormalizeLookupSlug(rawSlug);
        }

        var generated = NonAlphanumericRunRegex().Replace(name.ToLowerInvariant(), "-").Trim('-');
        if (generated.Length == 0)
        {
            throw new AppException("A valid slug could not be generated from the category name.");
        }

        if (generated.Length > MaxSlugLength)
        {
            generated = generated[..MaxSlugLength].TrimEnd('-');
        }

        if (generated.Length == 0)
        {
            throw new AppException("A valid slug could not be generated from the category name.");
        }

        return generated;
    }

    private static string? NormalizeDescription(string? rawDescription)
    {
        if (string.IsNullOrWhiteSpace(rawDescription))
        {
            return null;
        }

        var description = rawDescription.Trim();
        if (description.Length > MaxDescriptionLength)
        {
            throw new AppException($"Description must not exceed {MaxDescriptionLength} characters.");
        }

        return description;
    }

    private static string? NormalizeImageUrl(string? rawImageUrl)
    {
        if (string.IsNullOrWhiteSpace(rawImageUrl))
        {
            return null;
        }

        var imageUrl = rawImageUrl.Trim();
        if (imageUrl.Length > MaxImageUrlLength || imageUrl.Any(char.IsWhiteSpace))
        {
            throw new AppException($"Image URL must not exceed {MaxImageUrlLength} characters or contain whitespace.");
        }

        if (imageUrl.StartsWith('/'))
        {
            return imageUrl;
        }

        if (Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) &&
            uri.Scheme is "http" or "https")
        {
            return imageUrl;
        }

        throw new AppException("Image URL must be an http/https URL or a relative path starting with '/'.");
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex ValidSlugRegex();

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumericRunRegex();
}
