namespace ECommerce.Api.Shared.Auditing;

internal interface IAuditLog
{
    // Commit the mutation and append its optional audit entry in the same unit of work.
    // Previously committed audit entries are immutable and must be retained.
    Task<TResult> CommitAsync<TResult>(
        Func<CancellationToken, Task<(TResult Result, AuditEntry? Entry)>> mutation,
        CancellationToken cancellationToken);
}
