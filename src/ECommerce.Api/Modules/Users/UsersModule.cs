using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Application.UseCases;
using ECommerce.Api.Modules.Users.Persistence;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users;

internal static class UsersModule
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<AuditRequestContext>();
        services.AddScoped<IAuditLog, PreviewAuditLog>();
        services.AddScoped<IUserRepository, PreviewUserRepository>();
        services.AddScoped<UserAudit>();
        services.AddScoped<InsertUserUseCase>();
        services.AddScoped<UpdateUserUseCase>();
        services.AddScoped<DeleteUserUseCase>();
        services.AddScoped<ICrudService<Guid, UserDetails, UserDetails, UserDetails>, UserService>();
    }
}
