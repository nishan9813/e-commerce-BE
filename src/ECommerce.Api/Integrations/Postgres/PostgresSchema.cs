using System.Collections.Concurrent;
using Npgsql;

namespace ECommerce.Api.Integrations.Postgres;

internal static class PostgresSchema
{
    private static readonly ConcurrentDictionary<(NpgsqlDataSource Source, string Key), Lazy<Task>> Initialized = new();

    public static async Task EnsureOnceAsync(
        NpgsqlDataSource dataSource,
        string key,
        string sql,
        CancellationToken cancellationToken)
    {
        var cacheKey = (dataSource, key);
        var initializer = Initialized.GetOrAdd(
            cacheKey,
            static (entry, ddl) => new Lazy<Task>(async () =>
            {
                await using var command = entry.Source.CreateCommand(ddl);
                await command.ExecuteNonQueryAsync(CancellationToken.None);
            }),
            sql);

        try
        {
            await initializer.Value.WaitAsync(cancellationToken);
        }
        catch
        {
            if (initializer.IsValueCreated && initializer.Value.IsFaulted)
            {
                Initialized.TryRemove(cacheKey, out _);
            }

            throw;
        }
    }
}
