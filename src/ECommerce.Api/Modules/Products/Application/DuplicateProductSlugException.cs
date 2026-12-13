using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Products.Application;

internal sealed class DuplicateProductSlugException() : ConflictException("A product with this slug already exists.");
