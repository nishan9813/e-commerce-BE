using Microsoft.AspNetCore.WebUtilities;
using Npgsql;

namespace ECommerce.Api.Integrations.Postgres;

internal static class PostgresDatabase
{
    public static void Configure(WebApplicationBuilder builder)
    {
        var databaseUrl = builder.Configuration["DB_URL"];
        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            var connectionString = ParseDatabaseUrl(databaseUrl);
            builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
            builder.Services.AddScoped<PostgresTransactionContext>();
        }

        builder.Services.AddHealthChecks()
            .AddCheck<PostgresHealthCheck>("postgres", timeout: TimeSpan.FromSeconds(5));
    }

    private static string ParseDatabaseUrl(string databaseUrl)
    {
        try
        {
            if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var uri) ||
                uri.Scheme is not ("postgresql" or "postgres") || string.IsNullOrEmpty(uri.Host) ||
                uri.Port == 0 || uri.Fragment.Length != 0 || uri.AbsolutePath.Length < 2 ||
                uri.AbsolutePath.AsSpan(1).Contains('/'))
            {
                throw new FormatException();
            }

            var credentials = uri.UserInfo.Split(':', 2);
            var settings = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Database = Uri.UnescapeDataString(uri.AbsolutePath[1..]),
                Username = Uri.UnescapeDataString(credentials[0])
            };

            if (uri.Port > 0)
            {
                settings.Port = uri.Port;
            }

            if (credentials.Length == 2)
            {
                settings.Password = Uri.UnescapeDataString(credentials[1]);
            }

            foreach (var (name, values) in QueryHelpers.ParseQuery(uri.Query))
            {
                if (values.Count != 1)
                {
                    throw new FormatException();
                }

                var value = values[0]!;
                var keyword = name.ToLowerInvariant() switch
                {
                    "sslmode" => "SSL Mode",
                    "sslrootcert" => "Root Certificate",
                    "channel_binding" => "Channel Binding",
                    "connect_timeout" => "Timeout",
                    "application_name" => "Application Name",
                    _ => throw new FormatException()
                };

                settings[keyword] = keyword == "SSL Mode" ? value.Replace("-", "") : value;
            }

            return settings.ConnectionString;
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException or OverflowException)
        {
            throw new InvalidOperationException(
                "DB_URL must be a PostgreSQL URL with a host, database name, and supported connection options.");
        }
    }
}
