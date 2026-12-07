using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Users.Application;

namespace ECommerce.Api.Modules.Users.Api;

public sealed record UserRequest(
    [Required, EmailAddress, MaxLength(254), RegularExpression(@"[^\s@]+@[^\s@]+")] string Email,
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName)
{
    internal UserDetails ToDetails() => new(Email, FirstName, LastName);
}
