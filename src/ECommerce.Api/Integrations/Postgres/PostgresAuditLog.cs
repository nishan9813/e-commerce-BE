using System.Text.Json;
using ECommerce.Api.Shared.Auditing;
using Npgsql;
using NpgsqlTypes;

namespace ECommerce.Api.Integrations.Postgres;

internal sealed class PostgresAuditLog(
    NpgsqlDataSource dataSource,
    PostgresTransactionContext transactionContext) : IAuditLog
{
    private const string SchemaKey = "audit_logs";

    private const string EnsureSchemaSql = """
        CREATE TABLE IF NOT EXISTS audit_logs (
            id VARCHAR(32) PRIMARY KEY,
            entity VARCHAR(100) NOT NULL,
            entity_key VARCHAR(128) NOT NULL,
            operation VARCHAR(16) NOT NULL,
            before_data JSONB NULL,
            after_data JSONB NULL,
            requested_by TEXT NULL,
            requested_on TIMESTAMPTZ NOT NULL,
            responded_by TEXT NULL,
            responded_on TIMESTAMPTZ NOT NULL,
            resource VARCHAR(32) NULL
        );

        CREATE INDEX IF NOT EXISTS ix_audit_logs_entity_key_requested_on
            ON audit_logs (entity, entity_key, requested_on DESC);
        """;

    private const string InsertAuditSql = """
        INSERT INTO audit_logs (
            id,
            entity,
            entity_key,
            operation,
            before_data,
            after_data,
            requested_by,
            requested_on,
            responded_by,
            responded_on,
            resource
        )
        VALUES (
            @id,
            @entity,
            @entity_key,
            @operation,
            @before_data,
            @after_data,
            @requested_by,
            @requested_on,
            @responded_by,
            @responded_on,
            @resource
        );
        """;

    public async Task<TResult> CommitAsync<TResult>(
        Func<CancellationToken, Task<(TResult Result, AuditEntry? Entry)>> mutation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await PostgresSchema.EnsureOnceAsync(dataSource, SchemaKey, EnsureSchemaSql, cancellationToken);

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        using var _ = transactionContext.BeginScope(connection, transaction);
        var (result, entry) = await mutation(cancellationToken);

        if (entry is not null)
        {
            await AppendEntryAsync(connection, transaction, entry, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private static async Task AppendEntryAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        AuditEntry entry,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = InsertAuditSql;

        command.Parameters.AddWithValue("id", entry.Id);
        command.Parameters.AddWithValue("entity", entry.Entity);
        command.Parameters.AddWithValue("entity_key", entry.EntityKey);
        command.Parameters.AddWithValue("operation", entry.Operation.ToString());
        command.Parameters.Add(CreateJsonbParameter("before_data", entry.Before));
        command.Parameters.Add(CreateJsonbParameter("after_data", entry.After));
        command.Parameters.AddWithValue("requested_by", (object?)entry.RequestedBy ?? DBNull.Value);
        command.Parameters.AddWithValue("requested_on", entry.RequestedOn);
        command.Parameters.AddWithValue("responded_by", (object?)entry.RespondedBy ?? DBNull.Value);
        command.Parameters.AddWithValue("responded_on", entry.RespondedOn);
        command.Parameters.AddWithValue("resource", (object?)entry.Resource ?? DBNull.Value);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static NpgsqlParameter CreateJsonbParameter(string name, JsonElement? value) =>
        new(name, NpgsqlDbType.Jsonb)
        {
            Value = value is { } json ? json.GetRawText() : DBNull.Value
        };
}
