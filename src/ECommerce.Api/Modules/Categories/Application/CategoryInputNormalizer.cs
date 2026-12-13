using ECommerce.Api.Shared.Errors;
using ECommerce.Api.Shared.Validation;

namespace ECommerce.Api.Modules.Categories.Application;

internal static class CategoryInputNormalizer
{
    private const int MaxNameLength = 100;
    private const int MaxSlugLength = 120;
    private const int MaxDescriptionLength = 1000;
    private const int MaxImageUrlLength = 500;

    public static CategoryDetails Normalize(CategoryDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);

        var name = TextInputNormalizer.NormalizeRequiredText(details.Name, "Category name", MaxNameLength);
        var slug = TextInputNormalizer.NormalizeSlug(details.Slug, name, MaxSlugLength);
        var description = TextInputNormalizer.NormalizeOptionalText(
            details.Description, "Description", MaxDescriptionLength);
        var imageUrl = TextInputNormalizer.NormalizeImageUrl(details.ImageUrl, MaxImageUrlLength);

        if (details.DisplayOrder < 0)
        {
            throw new AppException("Display order must be 0 or greater.");
        }

        return new CategoryDetails(name, slug, description, details.ParentId, imageUrl, details.DisplayOrder, details.IsActive);
    }
}
