using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Products.Application;

internal sealed class DuplicateProductSkuException() : ConflictException("A product with this SKU already exists.");
