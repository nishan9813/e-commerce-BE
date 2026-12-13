using ECommerce.Api.Modules.Products.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Products.Application.UseCases;

internal sealed class DeleteProductUseCase(
    IProductRepository repository, IAuditLog auditLog, ProductAudit audit)
    : AbstractDeleteUseCase<Guid, Product?, bool>(auditLog)
{
    protected override Task ValidateAsync(Guid id, CancellationToken cancellationToken) => Task.CompletedTask;

    protected override Task<Product?> PrepareDataAsync(Guid id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken);

    protected override async Task<(bool Response, AuditChange? Change)> ApplyAsync(
        Product? before, CancellationToken cancellationToken)
    {
        if (before is null || !await repository.DeleteAsync(before.Id, cancellationToken))
        {
            return (false, null);
        }

        return (true, audit.Delete(before));
    }
}
