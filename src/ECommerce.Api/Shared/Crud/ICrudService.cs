namespace ECommerce.Api.Shared.Crud;

internal interface ICrudService<TId, TCreate, TUpdate, TResult>
    where TId : notnull
    where TResult : class
{
    Task<TResult> CreateAsync(TCreate request, CancellationToken cancellationToken);

    Task<TResult?> GetByIdAsync(TId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TResult>> ListAsync(int offset, int limit, CancellationToken cancellationToken);

    Task<TResult?> UpdateAsync(TId id, TUpdate request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(TId id, CancellationToken cancellationToken);
}
