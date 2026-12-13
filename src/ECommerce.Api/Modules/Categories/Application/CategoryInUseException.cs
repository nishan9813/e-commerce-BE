using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Categories.Application;

internal sealed class CategoryInUseException() : ConflictException("Category has child categories and cannot be deleted.");
