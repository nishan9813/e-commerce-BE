using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Users.Application.UseCases;

internal sealed class DeleteUserUseCase(IUserRepository repository, IAuditLog auditLog, UserAudit audit)
    : AbstractDeleteUseCase<Guid, User?, bool>(auditLog)
{
    protected override Task ValidateAsync(Guid id, CancellationToken cancellationToken) => Task.CompletedTask;

    protected override Task<User?> PrepareDataAsync(Guid id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken);

    protected override async Task<(bool Response, AuditChange? Change)> ApplyAsync(
        User? before, CancellationToken cancellationToken)
    {
        if (before is null || !await repository.DeleteAsync(before.Id, cancellationToken))
        {
            return (false, null);
        }

        return (true, audit.Delete(before));
    }
}
