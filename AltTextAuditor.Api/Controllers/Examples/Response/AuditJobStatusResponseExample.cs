using AltTextAuditor.Application.Models;
using Swashbuckle.AspNetCore.Filters;

namespace AltTextAuditor.Api.Controllers.Examples.Response;

public class AuditJobStatusResponseExample : IExamplesProvider<AuditJobStatusResponse>
{
    public AuditJobStatusResponse GetExamples() =>
        new(
            "6f55f0f4c7464f5b8d628bdc2d6d7c16",
            "completed",
            2,
            2,
            null);
}

