namespace ECommerce.Api.Modules.Users.Domain;

public sealed record User(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    internal string? PasswordHash { get; init; }
}
