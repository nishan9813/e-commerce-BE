using ECommerce.Api.Integrations.Postgres;
using ECommerce.Api.Modules.Categories;
using ECommerce.Api.Modules.Products;
using ECommerce.Api.Modules.Users;
using ECommerce.Api.Shared.Auditing;
using Npgsql;

namespace ECommerce.Api.Configuration;

internal static class ModulesConfig
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<AuditRequestContext>();
        services.AddScoped<IAuditLog>(sp =>
        {
            var dataSource = sp.GetService<NpgsqlDataSource>();
            return dataSource is null
                ? new PreviewAuditLog()
                : new PostgresAuditLog(dataSource, sp.GetRequiredService<PostgresTransactionContext>());
        });

        UsersModule.AddServices(services);
        CategoriesModule.AddServices(services);
        ProductsModule.AddServices(services);
    }
}
