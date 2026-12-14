using ECommerce.Api.Integrations.Postgres;
using ECommerce.Api.Modules.Categories.Persistence;
using ECommerce.Api.Modules.Products.Application;
using ECommerce.Api.Modules.Products.Domain;
using ECommerce.Api.Shared.Errors;
using Npgsql;
using NpgsqlTypes;

namespace ECommerce.Api.Modules.Products.Persistence;

internal sealed class PostgresProductRepository(
    NpgsqlDataSource dataSource,
    PostgresTransactionContext transactionContext) : IProductRepository
{
    private const string SchemaKey = "products";
    private const string SlugIndexName = "ux_products_slug_lower";
    private const string SkuIndexName = "ux_products_sku_lower";

    private const string EnsureSchemaSql = """
        CREATE TABLE IF NOT EXISTS products (
            id UUID PRIMARY KEY,
            category_id UUID NOT NULL REFERENCES categories(id) ON DELETE RESTRICT,
            name VARCHAR(150) NOT NULL,
            slug VARCHAR(180) NOT NULL,
            sku VARCHAR(64) NOT NULL,
            description VARCHAR(2000) NULL,
            price NUMERIC(12, 2) NOT NULL CHECK (price >= 0),
            currency VARCHAR(3) NOT NULL DEFAULT 'USD',
            stock_quantity INTEGER NOT NULL DEFAULT 0 CHECK (stock_quantity >= 0),
            image_url VARCHAR(500) NULL,
            is_active BOOLEAN NOT NULL DEFAULT TRUE,
            created_at TIMESTAMPTZ NOT NULL,
            updated_at TIMESTAMPTZ NOT NULL
        );

        CREATE UNIQUE INDEX IF NOT EXISTS ux_products_slug_lower
            ON products (LOWER(slug));

        CREATE UNIQUE INDEX IF NOT EXISTS ux_products_sku_lower
            ON products (LOWER(sku));

        CREATE INDEX IF NOT EXISTS ix_products_category_active
            ON products (category_id, is_active);

        CREATE INDEX IF NOT EXISTS ix_products_created_at_id
            ON products (created_at, id);
        """;

    private const string InsertSql = """
        INSERT INTO products (
            id,
            category_id,
            name,
            slug,
            sku,
            description,
            price,
            currency,
            stock_quantity,
            image_url,
            is_active,
            created_at,
            updated_at
        )
        VALUES (
            @id,
            @category_id,
            @name,
            @slug,
            @sku,
            @description,
            @price,
            @currency,
            @stock_quantity,
            @image_url,
            @is_active,
            @created_at,
            @updated_at
        )
        RETURNING id, category_id, name, slug, sku, description, price, currency, stock_quantity, image_url, is_active, created_at, updated_at;
        """;

    private const string SelectByIdSql = """
        SELECT id, category_id, name, slug, sku, description, price, currency, stock_quantity, image_url, is_active, created_at, updated_at
        FROM products
        WHERE id = @id;
        """;

    private const string SelectBySlugSql = """
        SELECT id, category_id, name, slug, sku, description, price, currency, stock_quantity, image_url, is_active, created_at, updated_at
        FROM products
        WHERE LOWER(slug) = LOWER(@slug);
        """;

    private const string SelectForUpdateSql = """
        SELECT id, category_id, name, slug, sku, description, price, currency, stock_quantity, image_url, is_active, created_at, updated_at
        FROM products
        WHERE id = @id
        FOR UPDATE;
        """;

    private const string ListSql = """
        SELECT id, category_id, name, slug, sku, description, price, currency, stock_quantity, image_url, is_active, created_at, updated_at
        FROM products
        WHERE (@category_id::uuid IS NULL OR category_id = @category_id)
          AND (@is_active::boolean IS NULL OR is_active = @is_active)
          AND (@search::text IS NULL OR name ILIKE @search ESCAPE '\' OR sku ILIKE @search ESCAPE '\')
        ORDER BY created_at ASC, id ASC
        LIMIT @limit OFFSET @offset;
        """;

    private const string UpdateSql = """
        UPDATE products
        SET category_id = @category_id,
            name = @name,
            slug = @slug,
            sku = @sku,
            description = @description,
            price = @price,
            currency = @currency,
            stock_quantity = @stock_quantity,
            image_url = @image_url,
            is_active = @is_active,
            updated_at = @updated_at
        WHERE id = @id
        RETURNING id, category_id, name, slug, sku, description, price, currency, stock_quantity, image_url, is_active, created_at, updated_at;
        """;

    private const string DeleteSql = """
        DELETE FROM products
        WHERE id = @id;
        """;

    private const string SelectPublicBaseSql = """
        SELECT p.id, p.category_id, c.name, c.slug, p.name, p.slug, p.sku, p.description, p.price, p.currency, p.stock_quantity, p.image_url
        FROM products p
        INNER JOIN categories c ON c.id = p.category_id
        WHERE p.is_active = TRUE
          AND c.is_active = TRUE
        """;

    private const string SelectPublicByIdSql = SelectPublicBaseSql + "\n  AND p.id = @id;";

    private const string SelectPublicBySlugSql = SelectPublicBaseSql + "\n  AND LOWER(p.slug) = LOWER(@slug);";

    private const string ListPublicSql = SelectPublicBaseSql + """

          AND (@category_id::uuid IS NULL OR p.category_id = @category_id)
          AND (@search::text IS NULL OR p.name ILIKE @search ESCAPE '\' OR p.sku ILIKE @search ESCAPE '\')
        ORDER BY p.created_at ASC, p.id ASC
        LIMIT @limit OFFSET @offset;
        """;

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, InsertSql);
            command.Parameters.AddWithValue("id", product.Id);
            BindMutableFields(
                command,
                product.CategoryId,
                product.Name,
                product.Slug,
                product.Sku,
                product.Description,
                product.Price,
                product.Currency,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive);
            command.Parameters.AddWithValue("created_at", product.CreatedAt);
            command.Parameters.AddWithValue("updated_at", product.UpdatedAt);

            return await ReadSingleAsync(command, cancellationToken)
                ?? throw new InvalidOperationException("Product insert did not return a row.");
        }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.ForeignKeyViolation)
        {
            throw MapConstraintException(ex);
        }
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectByIdSql);
        command.Parameters.AddWithValue("id", id);

        return await ReadSingleAsync(command, cancellationToken);
    }

    public async Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectBySlugSql);
        command.Parameters.AddWithValue("slug", slug);

        return await ReadSingleAsync(command, cancellationToken);
    }

    public Task<IReadOnlyList<Product>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        ListAsync(offset, limit, categoryId: null, isActive: null, search: null, cancellationToken);

    public async Task<IReadOnlyList<Product>> ListAsync(
        int offset,
        int limit,
        Guid? categoryId,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, ListSql);
        BindListFilters(command, offset, limit, categoryId, search);
        command.Parameters.Add(new NpgsqlParameter("is_active", NpgsqlDbType.Boolean)
        {
            Value = (object?)isActive ?? DBNull.Value
        });

        return await ReadListAsync(command, MapProduct, cancellationToken);
    }

    public async Task<PublicProductResult?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectPublicByIdSql);
        command.Parameters.AddWithValue("id", id);

        return await ReadSingleAsync(command, MapPublicProduct, cancellationToken);
    }

    public async Task<PublicProductResult?> GetPublicBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, SelectPublicBySlugSql);
        command.Parameters.AddWithValue("slug", slug);

        return await ReadSingleAsync(command, MapPublicProduct, cancellationToken);
    }

    public async Task<IReadOnlyList<PublicProductResult>> ListPublicAsync(
        int offset,
        int limit,
        Guid? categoryId,
        string? search,
        CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, ListPublicSql);
        BindListFilters(command, offset, limit, categoryId, search);

        return await ReadListAsync(command, MapPublicProduct, cancellationToken);
    }

    public async Task<Product?> UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        try
        {
            await using var command = transactionContext.CreateCommand(dataSource, UpdateSql);
            command.Parameters.AddWithValue("id", product.Id);
            BindMutableFields(
                command,
                product.CategoryId,
                product.Name,
                product.Slug,
                product.Sku,
                product.Description,
                product.Price,
                product.Currency,
                product.StockQuantity,
                product.ImageUrl,
                product.IsActive);
            command.Parameters.AddWithValue("updated_at", product.UpdatedAt);

            return await ReadSingleAsync(command, cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.ForeignKeyViolation)
        {
            throw MapConstraintException(ex);
        }
    }

    public async Task<(Product? Before, Product? After)> UpdateProductAsync(
        Guid id, ProductDetails details, DateTimeOffset updatedAt, CancellationToken cancellationToken)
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
                details.CategoryId,
                details.Name,
                details.Slug!,
                details.Sku,
                details.Description,
                details.Price,
                details.Currency!,
                details.StockQuantity,
                details.ImageUrl,
                details.IsActive);
            updateCommand.Parameters.AddWithValue("updated_at", updatedAt);

            var after = await ReadSingleAsync(updateCommand, cancellationToken);
            return (before, after);
        }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.ForeignKeyViolation)
        {
            throw MapConstraintException(ex);
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await EnsureSchemaAsync(cancellationToken);

        await using var command = transactionContext.CreateCommand(dataSource, DeleteSql);
        command.Parameters.AddWithValue("id", id);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        await PostgresCategoryRepository.EnsureSchemaAsync(dataSource, cancellationToken);
        await PostgresSchema.EnsureOnceAsync(dataSource, SchemaKey, EnsureSchemaSql, cancellationToken);
    }

    private static Exception MapConstraintException(PostgresException ex)
    {
        if (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return new AppException("Selected category was not found.");
        }

        return ex.ConstraintName switch
        {
            SkuIndexName => new DuplicateProductSkuException(),
            SlugIndexName => new DuplicateProductSlugException(),
            _ => new DuplicateProductSlugException()
        };
    }

    private static string EscapeLikePattern(string value) =>
        value.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");

    private static void BindMutableFields(
        NpgsqlCommand command,
        Guid categoryId,
        string name,
        string slug,
        string sku,
        string? description,
        decimal price,
        string currency,
        int stockQuantity,
        string? imageUrl,
        bool isActive)
    {
        command.Parameters.AddWithValue("category_id", categoryId);
        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("slug", slug);
        command.Parameters.AddWithValue("sku", sku);
        command.Parameters.AddWithValue("description", (object?)description ?? DBNull.Value);
        command.Parameters.AddWithValue("price", price);
        command.Parameters.AddWithValue("currency", currency);
        command.Parameters.AddWithValue("stock_quantity", stockQuantity);
        command.Parameters.AddWithValue("image_url", (object?)imageUrl ?? DBNull.Value);
        command.Parameters.AddWithValue("is_active", isActive);
    }

    private static void BindListFilters(
        NpgsqlCommand command,
        int offset,
        int limit,
        Guid? categoryId,
        string? search)
    {
        command.Parameters.Add(new NpgsqlParameter("category_id", NpgsqlDbType.Uuid)
        {
            Value = (object?)categoryId ?? DBNull.Value
        });
        command.Parameters.Add(new NpgsqlParameter("search", NpgsqlDbType.Text)
        {
            Value = search is null ? DBNull.Value : $"%{EscapeLikePattern(search)}%"
        });
        command.Parameters.AddWithValue("limit", limit);
        command.Parameters.AddWithValue("offset", offset);
    }

    private static Task<Product?> ReadSingleAsync(NpgsqlCommand command, CancellationToken cancellationToken) =>
        ReadSingleAsync(command, MapProduct, cancellationToken);

    private static async Task<T?> ReadSingleAsync<T>(
        NpgsqlCommand command, Func<NpgsqlDataReader, T> map, CancellationToken cancellationToken)
    {
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? map(reader) : default;
    }

    private static async Task<IReadOnlyList<T>> ReadListAsync<T>(
        NpgsqlCommand command, Func<NpgsqlDataReader, T> map, CancellationToken cancellationToken)
    {
        var items = new List<T>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(map(reader));
        }

        return items;
    }

    private static PublicProductResult MapPublicProduct(NpgsqlDataReader reader)
    {
        var stockQuantity = reader.GetInt32(10);
        return new PublicProductResult(
            Id: reader.GetGuid(0),
            CategoryId: reader.GetGuid(1),
            CategoryName: reader.GetString(2),
            CategorySlug: reader.GetString(3),
            Name: reader.GetString(4),
            Slug: reader.GetString(5),
            Sku: reader.GetString(6),
            Description: reader.IsDBNull(7) ? null : reader.GetString(7),
            Price: reader.GetDecimal(8),
            Currency: reader.GetString(9),
            StockQuantity: stockQuantity,
            InStock: stockQuantity > 0,
            ImageUrl: reader.IsDBNull(11) ? null : reader.GetString(11));
    }

    private static Product MapProduct(NpgsqlDataReader reader) =>
        new(
            Id: reader.GetGuid(0),
            CategoryId: reader.GetGuid(1),
            Name: reader.GetString(2),
            Slug: reader.GetString(3),
            Sku: reader.GetString(4),
            Description: reader.IsDBNull(5) ? null : reader.GetString(5),
            Price: reader.GetDecimal(6),
            Currency: reader.GetString(7),
            StockQuantity: reader.GetInt32(8),
            ImageUrl: reader.IsDBNull(9) ? null : reader.GetString(9),
            IsActive: reader.GetBoolean(10),
            CreatedAt: reader.GetFieldValue<DateTimeOffset>(11),
            UpdatedAt: reader.GetFieldValue<DateTimeOffset>(12));
}
