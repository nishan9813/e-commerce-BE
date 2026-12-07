using ECommerce.Api.Modules.Users;

namespace ECommerce.Api.Configuration;

internal static class ModulesConfig
{
    public static void AddServices(IServiceCollection services) => UsersModule.AddServices(services);
}
