using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Products.Application.UseCases;

internal static class CategorySelectionValidator
{
    public static async Task EnsureAvailableAsync(
        ICategoryRepository categories,
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new AppException("Selected category was not found.");

        if (!category.IsActive)
        {
            throw new AppException("Selected category is not available.");
        }
    }

    public static async Task EnsureAvailableForUpdateAsync(
        ICategoryRepository categories,
        Guid currentCategoryId,
        Guid targetCategoryId,
        bool targetIsActive,
        CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(targetCategoryId, cancellationToken)
            ?? throw new AppException("Selected category was not found.");

        if (!category.IsActive && (currentCategoryId != targetCategoryId || targetIsActive))
        {
            throw new AppException("Selected category is not available.");
        }
    }
}
