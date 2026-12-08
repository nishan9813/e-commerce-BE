using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users.Application;

public interface IUserRepository : ICrudRepository<User, Guid>
{
    // A stored update returns both snapshots. A preview returns only the proposed profile.
    Task<(User? Before, User? After)> UpdateProfileAsync(
        Guid id, UserDetails request, DateTimeOffset updatedAt, CancellationToken cancellationToken);
}
