namespace ECommerce.Api.Shared.Auditing;

internal sealed class PreviewAuditLog : IAuditLog
{
    public async Task<TResult> CommitAsync<TResult>(
        Func<CancellationToken, Task<(TResult Result, AuditEntry? Entry)>> mutation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var (response, _) = await mutation(cancellationToken);
        return response;
    }
}
