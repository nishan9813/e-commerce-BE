using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Domain;

namespace ECommerce.Api.Modules.Users.Persistence;

internal sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Lock sync = new();
    private readonly Dictionary<Guid, User> users = [];

    public Task<User> CreateAsync(User user, CancellationToken cancellationToken)
    {
        lock (sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            EnsureEmailAvailable(user);
            users.Add(user.Id, user);
            return Task.FromResult(user);
        }
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(users.GetValueOrDefault(id));
        }
    }

    public Task<IReadOnlyList<User>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        lock (sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IReadOnlyList<User> page = users.Values
                .OrderByDescending(user => user.CreatedAt)
                .ThenByDescending(user => user.Id)
                .Skip(offset)
                .Take(limit)
                .ToArray();
            return Task.FromResult(page);
        }
    }

    public Task<User?> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        lock (sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!users.ContainsKey(user.Id))
            {
                return Task.FromResult<User?>(null);
            }

            EnsureEmailAvailable(user);
            users[user.Id] = user;
            return Task.FromResult<User?>(user);
        }
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(users.Remove(id));
        }
    }

    private void EnsureEmailAvailable(User user)
    {
        if (users.Values.Any(existing => existing.Id != user.Id &&
            string.Equals(existing.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateUserEmailException();
        }
    }
}
