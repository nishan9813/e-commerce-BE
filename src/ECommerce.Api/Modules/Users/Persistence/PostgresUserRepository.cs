using ECommerce.Api.Integrations.Postgres;
using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Domain;
using Npgsql;

namespace ECommerce.Api.Modules.Users.Persistence;

internal sealed class PostgresUserRepository(
    NpgsqlDataSource dataSource,
    PostgresTransactionContext transactionContext) : IUserRepository
{
    private const string SchemaKey = "users";

    private const string EnsureSchemaSql = """
        CREATE TABLE IF NOT EXISTS users (
            id UUID PRIMARY KEY,
            email VARCHAR(254) NOT NULL,
            first_name VARCHAR(100) NOT NULL,
            last_name VARCHAR(100) NOT NULL,
            password_hash TEXT NOT NULL,
            created_at TIMESTAMPTZ NOT NULL,
            updated_at TIMESTAMPTZ NOT NULL
        );

        CREATE UNIQUE INDEX IF NOT EXISTS ux_users_email_lower
            ON users (LOWER(email));

        CREATE INDEX IF NOT EXISTS ix_users_created_at_id
            ON users (created_at, id);
        """;

    private const string InsertSql = """
        INSERT INTO users (id, email, first_name, last_name, password_hash, created_at, updated_at)
        VALUES (@id, @email, @first_name, @last_name, @password_hash, @created_at, @updated_at)
        RETURNING id, email, first_name, last_name, created_at, updated_at;
        """;

    private const string SelectByIdSql = """
        SELECT id, email, first_name, last_name, created_at, updated_at
        FROM users
        WHERE id = @id;
        """;

    private const string SelectForUpdateSql = """
        SELECT id, email, first_name, last_name, created_at, updated_at
        FROM users
        WHERE id = @id
        FOR UPDATE;
        """;

    private const string ListSql = """
        SELECT id, email, first_name, last_name, created_at, updated_at
        FROM users
        ORDER BY created_at ASC, id ASC
        LIMIT @limit OFFSET @offset;
        """;

    private const string UpdateSql = """
        UPDATE users
        SET email = @email,
            first_name = @first_name,
            last_name = @last_name,
            password_hash = COALESCE(@password_hash, password_hash),
            updated_at = @updated_at
        WHERE id = @id
        RETURNING id, email, first_name, last_name, created_at, updated_at;
        """;

    private const string UpdateProfileSql = """
        UPDATE users
        SET email = @email,
            first_name = @first_name,
            last_name = @last_name,
            updated_at = @updated_at
        WHERE id = @id
        RETURNING id, email, first_name, last_name, created_at, updated_at;
        """;

    private const string DeleteSql = """
        DELETE FROM users
        WHERE id = @id;
        """;

    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            throw new InvalidOperationException("User password hash is required.");
        }

        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, InsertSql);
            command.Parameters.AddWithValue("id", user.Id);
            command.Parameters.AddWithValue("email", user.Email);
            command.Parameters.AddWithValue("first_name", user.FirstName);
            command.Parameters.AddWithValue("last_name", user.LastName);
            command.Parameters.AddWithValue("password_hash", user.PasswordHash);
            command.Parameters.AddWithValue("created_at", user.CreatedAt);
            command.Parameters.AddWithValue("updated_at", user.UpdatedAt);

            return await ReadSingleAsync(command, cancellationToken)
                ?? throw new InvalidOperationException("User insert did not return a row.");
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateUserEmailException();
        }
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectByIdSql);
        command.Parameters.AddWithValue("id", id);

        return await ReadSingleAsync(command, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, ListSql);
        command.Parameters.AddWithValue("limit", limit);
        command.Parameters.AddWithValue("offset", offset);

        var users = new List<User>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(MapUser(reader));
        }

        return users;
    }

    public async Task<User?> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, UpdateSql);
            command.Parameters.AddWithValue("id", user.Id);
            command.Parameters.AddWithValue("email", user.Email);
            command.Parameters.AddWithValue("first_name", user.FirstName);
            command.Parameters.AddWithValue("last_name", user.LastName);
            command.Parameters.AddWithValue("password_hash", (object?)user.PasswordHash ?? DBNull.Value);
            command.Parameters.AddWithValue("updated_at", user.UpdatedAt);

            return await ReadSingleAsync(command, cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateUserEmailException();
        }
    }

    public async Task<(User? Before, User? After)> UpdateProfileAsync(
        Guid id, UserDetails request, DateTimeOffset updatedAt, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var selectCommand = transactionContext.CreateCommand(dataSource, SelectForUpdateSql);
        selectCommand.Parameters.AddWithValue("id", id);

        var before = await ReadSingleAsync(selectCommand, cancellationToken);
        if (before is null)
        {
            return (null, null);
        }

        try
        {
            await using var updateCommand = transactionContext.CreateCommand(dataSource, UpdateProfileSql);
            updateCommand.Parameters.AddWithValue("id", id);
            updateCommand.Parameters.AddWithValue("email", request.Email);
            updateCommand.Parameters.AddWithValue("first_name", request.FirstName);
            updateCommand.Parameters.AddWithValue("last_name", request.LastName);
            updateCommand.Parameters.AddWithValue("updated_at", updatedAt);

            var after = await ReadSingleAsync(updateCommand, cancellationToken);
            return (before, after);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateUserEmailException();
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, DeleteSql);
        command.Parameters.AddWithValue("id", id);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private Task EnsureSchemaAsync(CancellationToken cancellationToken) =>
        PostgresSchema.EnsureOnceAsync(dataSource, SchemaKey, EnsureSchemaSql, cancellationToken);

    private static async Task<User?> ReadSingleAsync(NpgsqlCommand command, CancellationToken cancellationToken)
    {
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapUser(reader) : null;
    }

    private static User MapUser(NpgsqlDataReader reader) =>
        new(
            Id: reader.GetGuid(0),
            Email: reader.GetString(1),
            FirstName: reader.GetString(2),
            LastName: reader.GetString(3),
            CreatedAt: reader.GetFieldValue<DateTimeOffset>(4),
            UpdatedAt: reader.GetFieldValue<DateTimeOffset>(5));
}
