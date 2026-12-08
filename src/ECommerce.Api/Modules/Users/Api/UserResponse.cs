using ECommerce.Api.Modules.Users.Application;

namespace ECommerce.Api.Modules.Users.Api;

public sealed record UserResponse(
    string Email,
    string FirstName,
    string LastName)
{
    internal static UserResponse FromDetails(UserDetails details) => new(details.Email, details.FirstName, details.LastName);
}
