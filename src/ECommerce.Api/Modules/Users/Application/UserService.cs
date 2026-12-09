using ECommerce.Api.Modules.Users.Application.UseCases;
using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users.Application;

internal sealed class UserService(
    IUserRepository repository,
    InsertUserUseCase insert,
    UpdateUserUseCase update,
    DeleteUserUseCase delete) : ICrudService<Guid, CreateUserInput, UserDetails, UserDetails>
{
    public async Task<UserDetails> CreateAsync(CreateUserInput request, CancellationToken cancellationToken) =>
        ToDetails(await insert.ExecuteAsync(request, cancellationToken));

    public async Task<UserDetails?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToDetails(user);
    }

    public async Task<IReadOnlyList<UserDetails>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        var users = await repository.ListAsync(offset, limit, cancellationToken);
        return users.Select(ToDetails).ToArray();
    }

    public async Task<UserDetails?> UpdateAsync(Guid id, UserDetails request, CancellationToken cancellationToken)
    {
        var user = await update.ExecuteAsync((id, request), cancellationToken);
        return user is null ? null : ToDetails(user);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        delete.ExecuteAsync(id, cancellationToken);

    private static UserDetails ToDetails(User user) => new(user.Email, user.FirstName, user.LastName);
}
