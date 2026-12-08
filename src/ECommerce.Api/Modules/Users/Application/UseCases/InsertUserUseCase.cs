using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Users.Application.UseCases;

internal sealed class InsertUserUseCase(IUserRepository repository, IAuditLog auditLog, UserAudit audit)
    : AbstractInsertUseCase<UserDetails, User, User>(auditLog)
{
    protected override Task ValidateAsync(UserDetails request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.CompletedTask;
    }

    protected override Task<User> PrepareDataAsync(UserDetails request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var user = new User(Guid.NewGuid(), request.Email, request.FirstName, request.LastName, now, now);
        return Task.FromResult(user);
    }

    protected override async Task<(User Response, AuditChange? Change)> ApplyAsync(
        User user, CancellationToken cancellationToken)
    {
        var created = await repository.CreateAsync(user, cancellationToken);
        return (created, audit.Insert(created));
    }
}
