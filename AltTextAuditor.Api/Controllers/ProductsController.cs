using AltTextAuditor.Api.Controllers.Examples.Response;
using AltTextAuditor.Api.Helpers;
using AltTextAuditor.Application.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;

[ApiController]
[Route("api/products")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ProductListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(ProductListResponseExample))]
    public async Task<IResult> GetProducts(
        [FromQuery] string? status,
        [FromQuery] string? after,
        [FromQuery] string? before,
        [FromQuery] int? pageSize,
        CancellationToken cancellationToken)
    {
        var response = await mediator.Send(
            new GetProductsQuery(HttpContext.GetShopifyContext(), status, after, before, pageSize ?? 50),
            cancellationToken);
        return Results.Ok(response);
    }
}
