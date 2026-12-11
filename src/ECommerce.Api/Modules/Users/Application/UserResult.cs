namespace ECommerce.Api.Modules.Users.Application;

public sealed record UserResult(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
