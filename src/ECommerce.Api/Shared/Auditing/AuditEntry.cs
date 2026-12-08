using System.Text.Json;

namespace ECommerce.Api.Shared.Auditing;

internal sealed class AuditEntry
{
    internal AuditEntry(string id, AuditOperation operation, AuditChange change,
        DateTimeOffset requestedOn, DateTimeOffset respondedOn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var hasBefore = change.Before is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) };
        var hasAfter = change.After is { ValueKind: not (JsonValueKind.Null or JsonValueKind.Undefined) };
        var validSnapshots = operation switch
        {
            AuditOperation.Add => change.Before is null && hasAfter,
            AuditOperation.Update => hasBefore && hasAfter,
            AuditOperation.Delete => hasBefore && change.After is null,
            _ => false
        };

        if (!validSnapshots)
        {
            throw new InvalidOperationException($"Invalid audit snapshots for {operation}.");
        }

        Id = id;
        Entity = change.Entity;
        EntityKey = change.EntityKey;
        Operation = operation;
        Before = change.Before?.Clone();
        After = change.After?.Clone();
        RequestedBy = change.ActorId;
        RequestedOn = requestedOn;
        RespondedOn = respondedOn;
        Resource = change.Resource;
    }

    public string Id { get; }
    public string Entity { get; }
    public string EntityKey { get; }
    public AuditOperation Operation { get; }
    public JsonElement? Before { get; }
    public JsonElement? After { get; }
    public string? RequestedBy { get; }
    public DateTimeOffset RequestedOn { get; }
    public string? RespondedBy => RequestedBy;
    public DateTimeOffset RespondedOn { get; }
    public string? Resource { get; }
}

internal enum AuditOperation
{
    Add,
    Update,
    Delete
}
