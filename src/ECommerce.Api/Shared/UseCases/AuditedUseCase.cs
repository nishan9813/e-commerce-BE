using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Shared.UseCases;

internal abstract class AuditedUseCase<TRequest, TResponse>(
    IAuditLog auditLog, AuditOperation operation, Func<string> generateAuditId)
    : IUseCase<TRequest, TResponse>
{
    public async Task<TResponse> ExecuteAsync(TRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var requestedOn = DateTimeOffset.UtcNow;
        await ValidateAsync(request, cancellationToken);

        return await auditLog.CommitAsync<TResponse>(async token =>
        {
            var (response, change) = await ApplyAsync(request, token);
            var entry = change is null ? null : new AuditEntry(
                generateAuditId(), operation, change, requestedOn, DateTimeOffset.UtcNow);

            return (response, entry);
        }, cancellationToken);
    }

    protected virtual Task ValidateAsync(TRequest request, CancellationToken cancellationToken) => Task.CompletedTask;

    protected abstract Task<(TResponse Response, AuditChange? Change)> ApplyAsync(
        TRequest request, CancellationToken cancellationToken);
}
