using System.Text.Json;
using AltTextAuditor.Application.Models;

namespace AltTextAuditor.Application.Services.Shopify;

public interface IShopifyGraphQlService
{
    Task<JsonDocument> SendAsync(
        ShopifyContext context,
        string query,
        object variables,
        CancellationToken cancellationToken);
}

