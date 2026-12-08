using ECommerce.Api.Shared.Errors;

namespace ECommerce.Api.Modules.Users.Application;

internal sealed class DuplicateUserEmailException() : ConflictException("This email is already registered");
