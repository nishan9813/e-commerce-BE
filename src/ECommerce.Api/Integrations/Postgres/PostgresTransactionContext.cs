using Npgsql;

namespace ECommerce.Api.Integrations.Postgres;

internal sealed class PostgresTransactionContext
{
    private static readonly AsyncLocal<PostgresTransaction?> Active = new();

    public PostgresTransaction? Current => Active.Value;

    public IDisposable BeginScope(NpgsqlConnection connection, NpgsqlTransaction transaction)
    {
        if (Active.Value is not null)
        {
            throw new InvalidOperationException("A PostgreSQL transaction scope is already active.");
        }

        var previous = Active.Value;
        Active.Value = new PostgresTransaction(connection, transaction);
        return new Scope(previous);
    }

    public NpgsqlCommand CreateCommand(NpgsqlDataSource dataSource, string sql)
    {
        var current = Active.Value;
        if (current is null)
        {
            return dataSource.CreateCommand(sql);
        }

        var command = current.Connection.CreateCommand();
        command.Transaction = current.Transaction;
        command.CommandText = sql;
        return command;
    }

    internal sealed record PostgresTransaction(NpgsqlConnection Connection, NpgsqlTransaction Transaction);

    private sealed class Scope(PostgresTransaction? previous) : IDisposable
    {
        private bool disposed;

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            Active.Value = previous;
            disposed = true;
        }
    }
}
