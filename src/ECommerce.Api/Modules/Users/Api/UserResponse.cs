using ECommerce.Api.Modules.Users.Domain;

namespace ECommerce.Api.Modules.Users.Api;

public sealed record UserResponse(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    internal static UserResponse FromUser(User user) =>
        new(user.Id, user.Email, user.FirstName, user.LastName, user.CreatedAt, user.UpdatedAt);
}
