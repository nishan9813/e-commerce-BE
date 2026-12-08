using System.Text.Json;
using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Modules.Users.Application.UseCases;

internal sealed class UserAudit(AuditRequestContext context)
{
    public AuditChange Insert(User user) => CreateChange(user.Id, null, user);

    public AuditChange Update(User before, User after) => CreateChange(after.Id, before, after);

    public AuditChange Delete(User user) => CreateChange(user.Id, user, null);

    private AuditChange CreateChange(Guid id, User? before, User? after) =>
        new(nameof(User), id.ToString(), Snapshot(before), Snapshot(after), context.ActorId, context.Resource);

    private static JsonElement? Snapshot(User? user) => user is null
        ? null
        : JsonSerializer.SerializeToElement(new { user.Email, user.FirstName, user.LastName }, JsonSerializerOptions.Web);
}
