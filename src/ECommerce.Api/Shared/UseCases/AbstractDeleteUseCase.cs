using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Shared.UseCases;

internal abstract class AbstractDeleteUseCase<TRequest, TResponse>(
    IAuditLog auditLog, Func<string>? generateAuditId = null)
    : AuditedUseCase<TRequest, TResponse>(auditLog, AuditOperation.Delete, generateAuditId);
