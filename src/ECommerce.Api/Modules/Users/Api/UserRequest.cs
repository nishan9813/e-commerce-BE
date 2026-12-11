using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Users.Application;

namespace ECommerce.Api.Modules.Users.Api;

public class UserRequest
{
    [Required, EmailAddress, MaxLength(254), RegularExpression(@"[^\s@]+@[^\s@]+")]
    public string Email { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    internal UserDetails ToDetails() => new(Email.Trim(), FirstName.Trim(), LastName.Trim());
}
