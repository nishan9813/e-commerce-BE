namespace ECommerce.Api.Modules.Users.Application;

public sealed class CreateUserInput(UserDetails profile, string password)
{
    internal UserDetails Profile { get; } = profile;
    internal string Password { get; } = password;
}
