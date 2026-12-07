using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Users.Application;
using ECommerce.Api.Modules.Users.Domain;
using ECommerce.Api.Shared.Crud;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Modules.Users.Api;

[ApiController]
[Route("api/users")]
public sealed class UsersController(ICrudService<Guid, UserDetails, UserDetails, User> users) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Create(UserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await users.CreateAsync(request.ToDetails(), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, UserResponse.FromUser(user));
        }
        catch (DuplicateUserEmailException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> List(
        [FromQuery, Range(0, int.MaxValue)] int offset = 0,
        [FromQuery, Range(1, 100)] int limit = 25,
        CancellationToken cancellationToken = default)
    {
        var page = await users.ListAsync(offset, limit, cancellationToken);
        return Ok(page.Select(UserResponse.FromUser).ToArray());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(UserResponse.FromUser(user));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserResponse>> Update(
        Guid id, UserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await users.UpdateAsync(id, request.ToDetails(), cancellationToken);
            return user is null ? NotFound() : Ok(UserResponse.FromUser(user));
        }
        catch (DuplicateUserEmailException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await users.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
