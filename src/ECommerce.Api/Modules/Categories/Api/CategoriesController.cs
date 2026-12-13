using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Categories.Application;
using ECommerce.Api.Shared.Errors;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Modules.Categories.Api;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> Create(
        CategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await categories.CreateAsync(request.ToDetails(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, CategoryResponse.FromResult(category));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> List(
        [FromQuery, Range(0, int.MaxValue)] int offset = 0,
        [FromQuery, Range(1, 100)] int limit = 25,
        [FromQuery] Guid? parentId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] bool rootOnly = false,
        CancellationToken cancellationToken = default)
    {
        if (rootOnly && parentId is not null)
        {
            throw new AppException("Cannot specify both parentId and rootOnly.");
        }

        var page = await categories.ListAsync(offset, limit, parentId, isActive, rootOnly, cancellationToken);
        return Ok(page.Select(CategoryResponse.FromResult).ToArray());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(id, cancellationToken);
        return category is null ? NotFound() : Ok(CategoryResponse.FromResult(category));
    }

    [HttpGet("slug/{slug}")]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var category = await categories.GetBySlugAsync(slug, cancellationToken);
        return category is null ? NotFound() : Ok(CategoryResponse.FromResult(category));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> Update(
        Guid id, CategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await categories.UpdateAsync(id, request.ToDetails(), cancellationToken);
        return category is null ? NotFound() : Ok(CategoryResponse.FromResult(category));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await categories.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
