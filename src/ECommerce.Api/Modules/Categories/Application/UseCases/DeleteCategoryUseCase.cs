using ECommerce.Api.Modules.Categories.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Categories.Application.UseCases;

internal sealed class DeleteCategoryUseCase(
    ICategoryRepository repository, IAuditLog auditLog, CategoryAudit audit)
    : AbstractDeleteUseCase<Guid, Category?, bool>(auditLog)
{
    protected override Task ValidateAsync(Guid id, CancellationToken cancellationToken) => Task.CompletedTask;

    protected override Task<Category?> PrepareDataAsync(Guid id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken);

    protected override async Task<(bool Response, AuditChange? Change)> ApplyAsync(
        Category? before, CancellationToken cancellationToken)
    {
        if (before is null || !await repository.DeleteAsync(before.Id, cancellationToken))
        {
            return (false, null);
        }

        return (true, audit.Delete(before));
    }
}
