using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Identifiers;

namespace ECommerce.Api.Shared.UseCases;

internal abstract class AuditedUseCase<TRequest, TPrepared, TResponse>(
    IAuditLog auditLog, AuditOperation operation, Func<string>? generateAuditId = null)
    : IUseCase<TRequest, TResponse>
{
    private readonly Func<string> createAuditId = generateAuditId ?? UuidGenerator.Generate;

    public async Task<TResponse> ExecuteAsync(TRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var requestedOn = DateTimeOffset.UtcNow;
        await ValidateAsync(request, cancellationToken);

        return await auditLog.CommitAsync<TResponse>(async token =>
        {
            var prepared = await PrepareDataAsync(request, token);
            var (response, change) = await ApplyAsync(prepared, token);
            var entry = change is null ? null : new AuditEntry(
                createAuditId(), operation, change, requestedOn, DateTimeOffset.UtcNow);

            return (response, entry);
        }, cancellationToken);
    }

    protected abstract Task ValidateAsync(TRequest request, CancellationToken cancellationToken);

    protected abstract Task<TPrepared> PrepareDataAsync(TRequest request, CancellationToken cancellationToken);

    protected abstract Task<(TResponse Response, AuditChange? Change)> ApplyAsync(
        TPrepared prepared, CancellationToken cancellationToken);
}
