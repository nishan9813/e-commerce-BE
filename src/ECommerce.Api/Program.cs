using ECommerce.Api.Configuration;
using ECommerce.Api.Integrations.Postgres;

var builder = WebApplication.CreateBuilder(args);
EnvironmentConfig.Load(builder);
PostgresDatabase.Configure(builder);
ApiConfig.AddServices(builder.Services);
ModulesConfig.AddServices(builder.Services);
SwaggerConfig.AddServices(builder.Services);

var app = builder.Build();
ApiConfig.Configure(app);
SwaggerConfig.Configure(app);
await app.RunAsync();
