using AltTextAuditor.Application.Commands.StartAudit;
using Swashbuckle.AspNetCore.Filters;

namespace AltTextAuditor.Api.Controllers.Examples.Response;

public class StartAuditResponseExample : IExamplesProvider<StartAuditResponse>
{
    public StartAuditResponse GetExamples() =>
        new(
            "6f55f0f4c7464f5b8d628bdc2d6d7c16",
            "Audit started");
}

