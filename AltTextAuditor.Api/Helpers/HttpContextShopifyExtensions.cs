using AltTextAuditor.Application.Models;

namespace AltTextAuditor.Api.Helpers;

public static class HttpContextShopifyExtensions
{
    public static ShopifyContext GetShopifyContext(this HttpContext httpContext) =>
        ShopifyContextMiddleware.GetRequiredShopifyContext(httpContext);
}
