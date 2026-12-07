using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users.Application;

public sealed class UserService(IUserRepository repository) : ICrudService<Guid, UserDetails, UserDetails, User>
{
    public Task<User> CreateAsync(UserDetails request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var user = new User(Guid.NewGuid(), request.Email.Trim(), request.FirstName.Trim(), request.LastName.Trim(),
            now, now);

        return repository.CreateAsync(user, cancellationToken);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<User>> ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
        repository.ListAsync(offset, limit, cancellationToken);

    public async Task<User?> UpdateAsync(Guid id, UserDetails request, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var updated = user with
        {
            Email = request.Email.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            UpdatedAt = DateTimeOffset.UtcNow
        };

        return await repository.UpdateAsync(updated, cancellationToken);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        repository.DeleteAsync(id, cancellationToken);
}
