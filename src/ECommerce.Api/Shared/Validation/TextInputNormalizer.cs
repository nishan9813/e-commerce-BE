using System.Text.RegularExpressions;
using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Shared.Validation;

internal static partial class TextInputNormalizer
{
    public static string NormalizeRequiredText(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AppException($"{fieldName} is required.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new AppException($"{fieldName} must not exceed {maxLength} characters.");
        }

        return trimmed;
    }

    public static string? NormalizeOptionalText(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new AppException($"{fieldName} must not exceed {maxLength} characters.");
        }

        return trimmed;
    }

    public static string NormalizeSlug(string? rawSlug, string sourceName, int maxLength)
    {
        if (!string.IsNullOrWhiteSpace(rawSlug))
        {
            return NormalizeLookupSlug(rawSlug, maxLength);
        }

        var generated = NonAlphanumericRunRegex().Replace(sourceName.ToLowerInvariant(), "-").Trim('-');
        if (generated.Length > maxLength)
        {
            generated = generated[..maxLength].TrimEnd('-');
        }

        if (generated.Length == 0)
        {
            throw new AppException("A valid slug could not be generated from the name.");
        }

        return generated;
    }

    public static string NormalizeLookupSlug(string slug, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new AppException("Slug is required.");
        }

        var normalized = slug.Trim().ToLowerInvariant();
        if (normalized.Length > maxLength || !ValidSlugRegex().IsMatch(normalized))
        {
            throw new AppException("Slug must contain only lowercase letters, numbers, and single hyphens.");
        }

        return normalized;
    }

    public static string? NormalizeImageUrl(string? rawImageUrl, int maxLength = 500)
    {
        if (string.IsNullOrWhiteSpace(rawImageUrl))
        {
            return null;
        }

        var imageUrl = rawImageUrl.Trim();
        if (imageUrl.Length > maxLength || imageUrl.Any(char.IsWhiteSpace))
        {
            throw new AppException($"Image URL must not exceed {maxLength} characters or contain whitespace.");
        }

        if (imageUrl.StartsWith('/'))
        {
            return imageUrl;
        }

        if (Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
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
