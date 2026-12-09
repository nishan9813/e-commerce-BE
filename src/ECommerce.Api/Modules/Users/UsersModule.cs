using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Application.UseCases;
using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Modules.Users.Persistence;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Crud;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Api.Modules.Users;

internal static class UsersModule
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<AuditRequestContext>();
        services.AddScoped<IAuditLog, PreviewAuditLog>();
        services.AddScoped<IUserRepository, PreviewUserRepository>();
        services.Configure<PasswordHasherOptions>(options => options.IterationCount = 220_000);
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<UserAudit>();
        services.AddScoped<InsertUserUseCase>();
        services.AddScoped<UpdateUserUseCase>();
        services.AddScoped<DeleteUserUseCase>();
        services.AddScoped<ICrudService<Guid, CreateUserInput, UserDetails, UserDetails>, UserService>();
    }
}
