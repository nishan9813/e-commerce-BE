using System.Security.Claims;

namespace ECommerce.Api.Shared.Auditing;

internal sealed class AuditRequestContext(IHttpContextAccessor accessor)
{
    public string? ActorId
    {
        get
        {
            var identity = accessor.HttpContext?.User.Identities.FirstOrDefault(identity => identity.IsAuthenticated);
            return identity?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? identity?.FindFirst("sub")?.Value;
        }
    }

    public string Resource => accessor.HttpContext is null ? "internal" : "api";
}
