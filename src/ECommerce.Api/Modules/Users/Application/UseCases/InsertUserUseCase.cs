using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Auditing;
using ECommerce.Api.Shared.Errors;
using ECommerce.Api.Shared.UseCases;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Api.Modules.Users.Application.UseCases;

internal sealed class InsertUserUseCase(
    IUserRepository repository, IAuditLog auditLog, UserAudit audit, IPasswordHasher<User> passwordHasher)
    : AbstractInsertUseCase<CreateUserInput, User, User>(auditLog)
{
    protected override Task ValidateAsync(CreateUserInput request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Profile);
        if (string.IsNullOrWhiteSpace(request.Profile.Email) ||
            string.IsNullOrWhiteSpace(request.Profile.FirstName) ||
            string.IsNullOrWhiteSpace(request.Profile.LastName))
        {
            throw new AppException("Email, first name, and last name are required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length is < 15 or > 128)
        {
            throw new AppException("Password must be between 15 and 128 characters.");
        }

        return Task.CompletedTask;
    }

    protected override Task<User> PrepareDataAsync(CreateUserInput request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var profile = request.Profile;
        var now = DateTimeOffset.UtcNow;
        var user = new User(
            Guid.CreateVersion7(),
            profile.Email.Trim(),
            profile.FirstName.Trim(),
            profile.LastName.Trim(),
            now,
            now);
        return Task.FromResult(user with { PasswordHash = passwordHasher.HashPassword(user, request.Password) });
    }

    protected override async Task<(User Response, AuditChange? Change)> ApplyAsync(
        User user, CancellationToken cancellationToken)
    {
        var created = await repository.CreateAsync(user, cancellationToken);
        return (created, audit.Insert(created));
    }
}
