using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Modules.Users.Persistence;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users;

internal static class UsersModule
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, InMemoryUserRepository>();
        services.AddScoped<ICrudService<Guid, UserDetails, UserDetails, User>, UserService>();
    }
}
