using Swashbuckle.AspNetCore.Filters;

namespace AltTextAuditor.Api.Controllers.Examples.Request;

public class StartAuditCommandExample : IExamplesProvider<List<string>>
{
    public List<string> GetExamples() =>
        [
            "gid://shopify/Product/9147479652651",
            "gid://shopify/Product/9147479685419",
        ];
}
