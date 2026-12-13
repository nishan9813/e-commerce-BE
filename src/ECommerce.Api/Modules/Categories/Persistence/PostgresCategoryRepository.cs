using ECommerce.Api.Integrations.Postgres;
using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Modules.Categories.Domain;
using ECommerce.Api.Shared.Errors;
using Npgsql;
using NpgsqlTypes;

namespace ECommerce.Api.Modules.Categories.Persistence;

internal sealed class PostgresCategoryRepository(
    NpgsqlDataSource dataSource,
    PostgresTransactionContext transactionContext) : ICategoryRepository
{
    private const string SchemaKey = "categories";

    private const string EnsureSchemaSql = """
        CREATE TABLE IF NOT EXISTS categories (
            id UUID PRIMARY KEY,
            name VARCHAR(100) NOT NULL,
            slug VARCHAR(120) NOT NULL,
            description VARCHAR(1000) NULL,
            parent_id UUID NULL REFERENCES categories(id) ON DELETE RESTRICT,
            image_url VARCHAR(500) NULL,
            display_order INTEGER NOT NULL DEFAULT 0,
            is_active BOOLEAN NOT NULL DEFAULT TRUE,
            created_at TIMESTAMPTZ NOT NULL,
            updated_at TIMESTAMPTZ NOT NULL
        );

        CREATE UNIQUE INDEX IF NOT EXISTS ux_categories_slug_lower
            ON categories (LOWER(slug));

        CREATE INDEX IF NOT EXISTS ix_categories_parent_display_order
            ON categories (parent_id, display_order, name, id);
        """;

    private const string InsertSql = """
        INSERT INTO categories (
            id,
            name,
            slug,
            description,
            parent_id,
            image_url,
            display_order,
            is_active,
            created_at,
            updated_at
        )
        VALUES (
            @id,
            @name,
            @slug,
            @description,
            @parent_id,
            @image_url,
            @display_order,
            @is_active,
            @created_at,
            @updated_at
        )
        RETURNING id, name, slug, description, parent_id, image_url, display_order, is_active, created_at, updated_at;
        """;

    private const string SelectByIdSql = """
        SELECT id, name, slug, description, parent_id, image_url, display_order, is_active, created_at, updated_at
        FROM categories
        WHERE id = @id;
        """;

    private const string SelectBySlugSql = """
        SELECT id, name, slug, description, parent_id, image_url, display_order, is_active, created_at, updated_at
        FROM categories
        WHERE LOWER(slug) = LOWER(@slug);
        """;

    private const string SelectForUpdateSql = """
        SELECT id, name, slug, description, parent_id, image_url, display_order, is_active, created_at, updated_at
        FROM categories
        WHERE id = @id
        FOR UPDATE;
        """;

    private const string ListSql = """
        SELECT id, name, slug, description, parent_id, image_url, display_order, is_active, created_at, updated_at
        FROM categories
        WHERE (@parent_id::uuid IS NULL OR parent_id = @parent_id)
          AND (@is_active::boolean IS NULL OR is_active = @is_active)
          AND (@root_only::boolean = FALSE OR parent_id IS NULL)
        ORDER BY display_order ASC, name ASC, id ASC
        LIMIT @limit OFFSET @offset;
        """;

    private const string UpdateSql = """
        UPDATE categories
        SET name = @name,
            slug = @slug,
            description = @description,
            parent_id = @parent_id,
            image_url = @image_url,
            display_order = @display_order,
            is_active = @is_active,
            updated_at = @updated_at
        WHERE id = @id
        RETURNING id, name, slug, description, parent_id, image_url, display_order, is_active, created_at, updated_at;
        """;

    private const string WouldCreateCycleSql = """
        WITH RECURSIVE ancestors AS (
            SELECT id, parent_id
            FROM categories
            WHERE id = @parent_id
            UNION ALL
            SELECT c.id, c.parent_id
            FROM categories c
            INNER JOIN ancestors a ON c.id = a.parent_id
        )
        SELECT EXISTS (SELECT 1 FROM ancestors WHERE id = @category_id);
        """;

    private const string DeleteSql = """
        DELETE FROM categories
        WHERE id = @id;
        """;

    public async Task<Category> CreateAsync(Category category, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, InsertSql);
            command.Parameters.AddWithValue("id", category.Id);
            BindMutableFields(
                command,
                category.Name,
                category.Slug,
                category.Description,
                category.ParentId,
                category.ImageUrl,
                category.DisplayOrder,
                category.IsActive);
            command.Parameters.AddWithValue("created_at", category.CreatedAt);
            command.Parameters.AddWithValue("updated_at", category.UpdatedAt);

            return await ReadSingleAsync(command, cancellationToken)
                ?? throw new InvalidOperationException("Category insert did not return a row.");
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateCategorySlugException();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new AppException("Parent category was not found.");
        }
    }

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectByIdSql);
        command.Parameters.AddWithValue("id", id);

        return await ReadSingleAsync(command, cancellationToken);
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectBySlugSql);
        command.Parameters.AddWithValue("slug", slug);

        return await ReadSingleAsync(command, cancellationToken);
    }

    public Task<IReadOnlyList<Category>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        ListAsync(offset, limit, parentId: null, isActive: null, rootOnly: false, cancellationToken);

    public async Task<IReadOnlyList<Category>> ListAsync(
        int offset,
        int limit,
        Guid? parentId,
        bool? isActive,
        bool rootOnly,
        CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, ListSql);
        command.Parameters.Add(new NpgsqlParameter("parent_id", NpgsqlDbType.Uuid)
        {
            Value = (object?)parentId ?? DBNull.Value
        });
        command.Parameters.Add(new NpgsqlParameter("is_active", NpgsqlDbType.Boolean)
        {
            Value = (object?)isActive ?? DBNull.Value
        });
        command.Parameters.AddWithValue("root_only", rootOnly);
        command.Parameters.AddWithValue("limit", limit);
        command.Parameters.AddWithValue("offset", offset);

        var categories = new List<Category>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            categories.Add(MapCategory(reader));
        }

        return categories;
    }

    public async Task<Category?> UpdateAsync(Category category, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, UpdateSql);
            command.Parameters.AddWithValue("id", category.Id);
            BindMutableFields(
                command,
                category.Name,
                category.Slug,
                category.Description,
                category.ParentId,
                category.ImageUrl,
                category.DisplayOrder,
                category.IsActive);
            command.Parameters.AddWithValue("updated_at", category.UpdatedAt);

            return await ReadSingleAsync(command, cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateCategorySlugException();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new AppException("Parent category was not found.");
        }
    }

    public async Task<(Category? Before, Category? After)> UpdateCategoryAsync(
        Guid id, CategoryDetails details, DateTimeOffset updatedAt, CancellationToken cancellationToken)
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
            await using var updateCommand = transactionContext.CreateCommand(dataSource, UpdateSql);
            updateCommand.Parameters.AddWithValue("id", id);
            BindMutableFields(
                updateCommand,
                details.Name,
                details.Slug!,
                details.Description,
                details.ParentId,
                details.ImageUrl,
                details.DisplayOrder,
                details.IsActive);
            updateCommand.Parameters.AddWithValue("updated_at", updatedAt);

            var after = await ReadSingleAsync(updateCommand, cancellationToken);
            return (before, after);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new DuplicateCategorySlugException();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new AppException("Parent category was not found.");
        }
    }

    public async Task<bool> WouldCreateCycleAsync(
        Guid categoryId, Guid parentId, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, WouldCreateCycleSql);
        command.Parameters.AddWithValue("category_id", categoryId);
        command.Parameters.AddWithValue("parent_id", parentId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, DeleteSql);
            command.Parameters.AddWithValue("id", id);

            return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
        }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation)
        {
            throw new CategoryInUseException();
        }
    }

    internal static Task EnsureSchemaAsync(NpgsqlDataSource dataSource, CancellationToken cancellationToken) =>
        PostgresSchema.EnsureOnceAsync(dataSource, SchemaKey, EnsureSchemaSql, cancellationToken);

    private Task EnsureSchemaAsync(CancellationToken cancellationToken) =>
        EnsureSchemaAsync(dataSource, cancellationToken);

    private static void BindMutableFields(
        NpgsqlCommand command,
        string name,
        string slug,
        string? description,
        Guid? parentId,
        string? imageUrl,
        int displayOrder,
        bool isActive)
    {
        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("slug", slug);
        command.Parameters.AddWithValue("description", (object?)description ?? DBNull.Value);
        command.Parameters.Add(new NpgsqlParameter("parent_id", NpgsqlDbType.Uuid)
        {
            Value = (object?)parentId ?? DBNull.Value
        });
        command.Parameters.AddWithValue("image_url", (object?)imageUrl ?? DBNull.Value);
        command.Parameters.AddWithValue("display_order", displayOrder);
        command.Parameters.AddWithValue("is_active", isActive);
    }

    private static async Task<Category?> ReadSingleAsync(NpgsqlCommand command, CancellationToken cancellationToken)
    {
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapCategory(reader) : null;
    }

    private static Category MapCategory(NpgsqlDataReader reader) =>
        new(
            Id: reader.GetGuid(0),
            Name: reader.GetString(1),
            Slug: reader.GetString(2),
            Description: reader.IsDBNull(3) ? null : reader.GetString(3),
            ParentId: reader.IsDBNull(4) ? null : reader.GetGuid(4),
            ImageUrl: reader.IsDBNull(5) ? null : reader.GetString(5),
            DisplayOrder: reader.GetInt32(6),
            IsActive: reader.GetBoolean(7),
            CreatedAt: reader.GetFieldValue<DateTimeOffset>(8),
            UpdatedAt: reader.GetFieldValue<DateTimeOffset>(9));
}
