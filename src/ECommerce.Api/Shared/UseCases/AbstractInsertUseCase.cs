using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Shared.UseCases;

internal abstract class AbstractInsertUseCase<TRequest, TResponse>(
    IAuditLog auditLog, Func<string>? generateAuditId = null)
    : AuditedUseCase<TRequest, TResponse>(auditLog, AuditOperation.Add, generateAuditId);
