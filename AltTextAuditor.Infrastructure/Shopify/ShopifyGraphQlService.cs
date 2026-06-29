using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Services.Shopify;

namespace AltTextAuditor.Infrastructure.Shopify;

public class ShopifyGraphQlService(HttpClient httpClient) : IShopifyGraphQlService
{
    private const string ApiVersion = "2026-04";

    public async Task<JsonDocument> SendAsync(
        ShopifyContext context,
        string query,
        object variables,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://{context.Shop}/admin/api/{ApiVersion}/graphql.json");

        request.Headers.Add("X-Shopify-Access-Token", context.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = JsonContent.Create(new { query, variables });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Shopify API returned {(int)response.StatusCode}: {responseBody}");
        }

        var document = JsonDocument.Parse(responseBody);
        if (document.RootElement.TryGetProperty("errors", out var errors))
        {
            throw new InvalidOperationException($"Shopify GraphQL errors: {errors}");
        }

        return document;
    }
}
