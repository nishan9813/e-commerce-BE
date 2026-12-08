namespace ECommerce.Api.Shared.Errors;

internal abstract class ConflictException(string message) : AppException(message);
