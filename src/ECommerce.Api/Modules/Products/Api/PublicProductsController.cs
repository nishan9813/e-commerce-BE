using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Modules.Products.Application;
using ECommerce.Api.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Modules.Products.Api;

[ApiController]
[AllowAnonymous]
[Route("api/public/products")]
public sealed class PublicProductsController(IProductService products) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PublicProductResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<IReadOnlyDictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PublicProductResponse>>> List(
        [FromQuery, Range(0, int.MaxValue)] int offset = 0,
        [FromQuery, Range(1, 100)] int limit = 25,
        [FromQuery] Guid? categoryId = null,
        [FromQuery, MaxLength(100)] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var page = await products.ListPublicAsync(offset, limit, categoryId, search, cancellationToken);
        return Ok(page.Select(PublicProductResponse.FromResult).ToArray());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<PublicProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.GetPublicByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(PublicProductResponse.FromResult(product));
    }

    [HttpGet("slug/{slug}")]
    [ProducesResponseType<PublicProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicProductResponse>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var product = await products.GetPublicBySlugAsync(slug, cancellationToken);
        return product is null ? NotFound() : Ok(PublicProductResponse.FromResult(product));
    }
}
