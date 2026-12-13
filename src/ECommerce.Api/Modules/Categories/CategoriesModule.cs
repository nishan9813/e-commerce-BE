using ECommerce.Api.Integrations.Postgres;
using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Modules.Categories.Application.UseCases;
using ECommerce.Api.Modules.Categories.Persistence;
using ECommerce.Api.Shared.Crud;
using Npgsql;

namespace ECommerce.Api.Modules.Categories;

internal static class CategoriesModule
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository>(sp =>
        {
            var dataSource = sp.GetService<NpgsqlDataSource>();
            return dataSource is null
                ? new PreviewCategoryRepository()
                : new PostgresCategoryRepository(dataSource, sp.GetRequiredService<PostgresTransactionContext>());
        });

        services.AddScoped<CategoryAudit>();
        services.AddScoped<InsertCategoryUseCase>();
        services.AddScoped<UpdateCategoryUseCase>();
        services.AddScoped<DeleteCategoryUseCase>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICrudService<Guid, CategoryDetails, CategoryDetails, CategoryResult>>(
            sp => sp.GetRequiredService<ICategoryService>());
    }
}
