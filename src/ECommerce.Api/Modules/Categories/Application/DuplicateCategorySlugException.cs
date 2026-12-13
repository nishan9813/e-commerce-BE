using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Categories.Application;

internal sealed class DuplicateCategorySlugException() : ConflictException("A category with this slug already exists.");
