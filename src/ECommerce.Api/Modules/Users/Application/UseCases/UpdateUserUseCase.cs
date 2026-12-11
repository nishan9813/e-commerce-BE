using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Errors;
using ECommerce.Api.Shared.UseCases;

namespace ECommerce.Api.Modules.Users.Application.UseCases;

internal sealed class UpdateUserUseCase(IUserRepository repository, IAuditLog auditLog, UserAudit audit)
    : AbstractUpdateUseCase<(Guid Id, UserDetails Details), UserProfileUpdate, User?>(auditLog)
{
    protected override Task ValidateAsync(
        (Guid Id, UserDetails Details) request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request.Details);
        if (string.IsNullOrWhiteSpace(request.Details.Email) ||
            string.IsNullOrWhiteSpace(request.Details.FirstName) ||
            string.IsNullOrWhiteSpace(request.Details.LastName))
        {
            throw new AppException("Email, first name, and last name are required.");
        }

        return Task.CompletedTask;
    }

    protected override Task<UserProfileUpdate> PrepareDataAsync(
        (Guid Id, UserDetails Details) request, CancellationToken cancellationToken)
    {
        var details = new UserDetails(
            request.Details.Email.Trim(),
            request.Details.FirstName.Trim(),
            request.Details.LastName.Trim());
        return Task.FromResult(new UserProfileUpdate(request.Id, details, DateTimeOffset.UtcNow));
    }

    protected override async Task<(User? Response, AuditChange? Change)> ApplyAsync(
        UserProfileUpdate update, CancellationToken cancellationToken)
    {
        var (before, after) = await repository.UpdateProfileAsync(
            update.Id, update.Details, update.UpdatedAt, cancellationToken);
        return (after, before is null || after is null ? null : audit.Update(before, after));
    }
}

internal sealed record UserProfileUpdate(Guid Id, UserDetails Details, DateTimeOffset UpdatedAt);
