using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Users.Application;

namespace ECommerce.Api.Modules.Users.Api;

public sealed class CreateUserRequest : UserRequest
{
    [Required, DataType(DataType.Password)]
    public string Password { get; init; } = string.Empty;

    internal CreateUserInput ToInput() => new(ToDetails(), Password);
}
