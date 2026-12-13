using ECommerce.Api.Integrations.Postgres;
using ECommerce.Api.Modules.Products.Application;
using ECommerce.Api.Modules.Products.Application.UseCases;
using ECommerce.Api.Modules.Products.Persistence;
using ECommerce.Api.Shared.Crud;
using Npgsql;

namespace ECommerce.Api.Modules.Products;

internal static class ProductsModule
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<IProductRepository>(sp =>
        {
            var dataSource = sp.GetService<NpgsqlDataSource>();
            return dataSource is null
                ? new PreviewProductRepository()
                : new PostgresProductRepository(dataSource, sp.GetRequiredService<PostgresTransactionContext>());
        });

        services.AddScoped<ProductAudit>();
        services.AddScoped<InsertProductUseCase>();
        services.AddScoped<UpdateProductUseCase>();
        services.AddScoped<DeleteProductUseCase>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICrudService<Guid, ProductDetails, ProductDetails, ProductResult>>(
            sp => sp.GetRequiredService<IProductService>());
    }
}
