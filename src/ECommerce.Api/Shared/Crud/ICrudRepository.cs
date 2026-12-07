namespace ECommerce.Api.Shared.Crud;

internal interface ICrudRepository<TEntity, TId>
    where TEntity : class
    where TId : notnull
{
    Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken);

    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TEntity>> ListAsync(int offset, int limit, CancellationToken cancellationToken);

    Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(TId id, CancellationToken cancellationToken);
}
