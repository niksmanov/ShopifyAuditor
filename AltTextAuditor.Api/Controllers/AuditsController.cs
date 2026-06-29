using AltTextAuditor.Api.Controllers.Examples.Request;
using AltTextAuditor.Api.Controllers.Examples.Response;
using AltTextAuditor.Api.Helpers;
using AltTextAuditor.Application.Commands.StartAudit;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Services.AuditJob;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;

[ApiController]
[Route("api/audits")]
public class AuditsController(
    IMediator mediator,
    IAuditJobService store) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(StartAuditResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [SwaggerRequestExample(typeof(List<string>), typeof(StartAuditCommandExample))]
    [SwaggerResponseExample(StatusCodes.Status202Accepted, typeof(StartAuditResponseExample))]
    public async Task<IResult> StartAudit(
        [FromBody] List<string> productIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new StartAuditCommand(HttpContext.GetShopifyContext(), productIds);
            var response = await mediator.Send(command, cancellationToken);
            return Results.Accepted($"/api/audits/{response.JobId}", response);
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{jobId}")]
    [ProducesResponseType(typeof(AuditJobStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AuditJobStatusResponseExample))]
    public IResult GetAudit(string jobId)
    {
        var job = store.Get(jobId);
        return job is null ? Results.NotFound() : Results.Ok(job);
    }
}
