using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AltTextAuditor.Api.Helpers;

public class ShopifyHeadersOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.RelativePath?.StartsWith("api/", StringComparison.OrdinalIgnoreCase) != true ||
            context.ApiDescription.RelativePath.StartsWith("api/health", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        operation.Parameters ??= [];
        operation.Parameters.Add(CreateHeader(
            "X-Shopify-Shop-Domain",
            "Shop domain, for example your-store.myshopify.com.",
            required: true));
        operation.Parameters.Add(CreateHeader(
            "X-Shopify-Access-Token",
            "Shopify Admin API access token from the authenticated frontend server session.",
            required: true));
        operation.Parameters.Add(CreateHeader(
            "X-AltTextAuditor-Key",
            "Optional in Development. Required outside Development when AltTextAuditor:InternalApiKey is configured.",
            required: false));
    }

    private static OpenApiParameter CreateHeader(string name, string description, bool required) =>
        new()
        {
            Name = name,
            In = ParameterLocation.Header,
            Required = required,
            Description = description,
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
            },
        };
}
