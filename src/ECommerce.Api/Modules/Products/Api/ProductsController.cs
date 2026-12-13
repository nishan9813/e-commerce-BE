using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Products.Application;
using ECommerce.Api.Shared.Errors;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Modules.Products.Api;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductService products) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductResponse>> Create(
        ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await products.CreateAsync(request.ToDetails(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ProductResponse.FromResult(product));
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> List(
        [FromQuery, Range(0, int.MaxValue)] int offset = 0,
        [FromQuery, Range(1, 100)] int limit = 25,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery, MaxLength(100)] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var page = await products.ListAsync(offset, limit, categoryId, isActive, search, cancellationToken);
        return Ok(page.Select(ProductResponse.FromResult).ToArray());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(ProductResponse.FromResult(product));
    }

    [HttpGet("slug/{slug}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var product = await products.GetBySlugAsync(slug, cancellationToken);
        return product is null ? NotFound() : Ok(ProductResponse.FromResult(product));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductResponse>> Update(
        Guid id, ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await products.UpdateAsync(id, request.ToDetails(), cancellationToken);
        return product is null ? NotFound() : Ok(ProductResponse.FromResult(product));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await products.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
