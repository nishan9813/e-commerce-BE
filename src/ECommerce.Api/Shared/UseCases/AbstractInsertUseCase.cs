using ECommerce.Api.Shared.Auditing;

namespace ECommerce.Api.Shared.UseCases;

internal abstract class AbstractInsertUseCase<TRequest, TPrepared, TResponse>(
    IAuditLog auditLog, Func<string>? generateAuditId = null)
    : AuditedUseCase<TRequest, TPrepared, TResponse>(auditLog, AuditOperation.Add, generateAuditId);
