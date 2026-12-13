using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Categories.Application;

internal sealed class CategoryInUseException()
    : ConflictException("Category is referenced by child categories or products and cannot be deleted.");
