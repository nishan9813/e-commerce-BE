using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users.Application;

public interface IUserRepository : ICrudRepository<User, Guid>
{
}
