namespace ECommerce.Api.Modules.Users.Application;

internal sealed class DuplicateUserEmailException() : Exception("Email address is already in use.");
