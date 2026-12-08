using System.Text.Json;

namespace ECommerce.Api.Shared.Auditing;

internal sealed record AuditChange(
    string Entity,
    string EntityKey,
    JsonElement? Before,
    JsonElement? After,
    string? ActorId,
    string? Resource);
