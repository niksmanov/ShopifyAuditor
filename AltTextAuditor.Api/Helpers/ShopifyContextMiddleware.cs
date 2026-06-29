using System.Text.RegularExpressions;
using AltTextAuditor.Application.Models;

namespace AltTextAuditor.Api.Helpers;

public partial class ShopifyContextMiddleware(RequestDelegate next, IConfiguration configuration)
{
    private const string ContextItemKey = "AltTextAuditor.ShopifyContext";

    public async Task InvokeAsync(HttpContext httpContext)
    {
        var expectedApiKey = configuration["AltTextAuditor:InternalApiKey"];
        if (!string.IsNullOrWhiteSpace(expectedApiKey))
        {
            var providedApiKey = httpContext.Request.Headers["X-AltTextAuditor-Key"].ToString();
            if (!string.Equals(providedApiKey, expectedApiKey, StringComparison.Ordinal))
            {
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
        }

        var shop = httpContext.Request.Headers["X-Shopify-Shop-Domain"].ToString();
        var accessToken = httpContext.Request.Headers["X-Shopify-Access-Token"].ToString();

        if (string.IsNullOrWhiteSpace(shop) || string.IsNullOrWhiteSpace(accessToken))
        {
            await WriteBadRequestAsync(httpContext, "Missing Shopify shop or access token headers.");
            return;
        }

        if (!ShopDomainRegex().IsMatch(shop))
        {
            await WriteBadRequestAsync(httpContext, "Invalid Shopify shop domain.");
            return;
        }

        httpContext.Items[ContextItemKey] = new ShopifyContext(shop, accessToken);
        await next(httpContext);
    }

    public static ShopifyContext GetRequiredShopifyContext(HttpContext httpContext)
    {
        if (httpContext.Items.TryGetValue(ContextItemKey, out var value) &&
            value is ShopifyContext context)
        {
            return context;
        }

        throw new InvalidOperationException("Shopify context was not established for this request.");
    }

    private static async Task WriteBadRequestAsync(HttpContext httpContext, string message)
    {
        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(new { message });
    }

    [GeneratedRegex(@"^[a-zA-Z0-9][a-zA-Z0-9-]*\.myshopify\.com$")]
    private static partial Regex ShopDomainRegex();
}

