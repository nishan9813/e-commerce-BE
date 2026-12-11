using ECommerce.Api.Modules.Users.Application.UseCases;
using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Crud;

namespace ECommerce.Api.Modules.Users.Application;

internal sealed class UserService(
    IUserRepository repository,
    InsertUserUseCase insert,
    UpdateUserUseCase update,
    DeleteUserUseCase delete) : ICrudService<Guid, CreateUserInput, UserDetails, UserResult>
{
    public async Task<UserResult> CreateAsync(CreateUserInput request, CancellationToken cancellationToken) =>
        ToResult(await insert.ExecuteAsync(request, cancellationToken));

    public async Task<UserResult?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToResult(user);
    }

    public async Task<IReadOnlyList<UserResult>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        var users = await repository.ListAsync(offset, limit, cancellationToken);
        return users.Select(ToResult).ToArray();
    }

    public async Task<UserResult?> UpdateAsync(Guid id, UserDetails request, CancellationToken cancellationToken)
    {
        var user = await update.ExecuteAsync((id, request), cancellationToken);
        return user is null ? null : ToResult(user);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        delete.ExecuteAsync(id, cancellationToken);

    private static UserResult ToResult(User user) =>
        new(user.Id, user.Email, user.FirstName, user.LastName, user.CreatedAt, user.UpdatedAt);
}
