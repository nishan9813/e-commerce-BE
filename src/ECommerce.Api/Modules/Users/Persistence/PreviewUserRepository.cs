using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Domain;

namespace ECommerce.Api.Modules.Users.Persistence;

internal sealed class PreviewUserRepository : IUserRepository
{
    public Task<User> CreateAsync(User user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(user);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<User?>(null);
    }

    public Task<IReadOnlyList<User>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<User>>([]);
    }

    public Task<User?> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<User?>(user);
    }

    public async Task<(User? Before, User? After)> UpdateProfileAsync(
        Guid id, UserDetails request, DateTimeOffset updatedAt, CancellationToken cancellationToken)
    {
        var profile = new User(id, request.Email, request.FirstName, request.LastName, updatedAt, updatedAt);
        return (null, await UpdateAsync(profile, cancellationToken));
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(false);
    }
}
