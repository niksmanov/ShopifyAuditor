using System.Text.Json;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queries.GetProducts;
using AltTextAuditor.Application.Services.Product;
using AltTextAuditor.Application.Services.Shopify;
using AltTextAuditor.Domain.Audits;
using AltTextAuditor.Domain.Products;

namespace AltTextAuditor.Infrastructure.Shopify;

public class ShopifyProductService(IShopifyGraphQlService shopify) : IProductService
{
    private const string Namespace = "alt_text_auditor";

    public async Task<ProductListResponse> GetProductsAsync(
        ShopifyContext context,
        string? statusFilter,
        string? after,
        string? before,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var products = new List<ProductSummary>();
        ProductPageInfo lastPageInfo = new(false, false, null, null);
        var cursor = after;
        var remainingAttempts = 10;

        while (products.Count < pageSize && remainingAttempts-- > 0)
        {
            var page = await FetchProductPageAsync(
                context,
                before is null ? pageSize : null,
                cursor,
                before is not null ? pageSize : null,
                before,
                cancellationToken);
            lastPageInfo = page.PageInfo;

            foreach (var product in page.Products)
            {
                if (StatusMatches(product.Status, statusFilter))
                {
                    products.Add(product);
                }

                if (products.Count == pageSize)
                {
                    break;
                }
            }

            if (before is not null || !page.PageInfo.HasNextPage)
            {
                break;
            }

            cursor = page.PageInfo.EndCursor;
        }

        return new ProductListResponse(products, lastPageInfo);
    }

    public async Task<ProductForAudit> GetProductForAuditAsync(
        ShopifyContext context,
        string productId,
        CancellationToken cancellationToken)
    {
        const string query = """
            query AltTextAuditorProduct($id: ID!) {
              product: node(id: $id) {
                ... on Product {
                  id
                  title
                  descriptionHtml
                  media(first: 100) {
                    nodes {
                      ... on MediaImage {
                        id
                        image {
                          url
                          altText
                        }
                      }
                    }
                  }
                }
              }
            }
            """;

        using var document = await shopify.SendAsync(context, query, new { id = productId }, cancellationToken);
        var product = document.RootElement.GetProperty("data").GetProperty("product");

        var images = new List<ProductImage>();
        foreach (var media in product.GetProperty("media").GetProperty("nodes").EnumerateArray())
        {
            if (!media.TryGetProperty("image", out var image) || image.ValueKind is JsonValueKind.Null)
            {
                continue;
            }

            images.Add(new ProductImage(
                media.GetProperty("id").GetString(),
                GetNullableString(image, "url"),
                GetNullableString(image, "altText")));
        }

        return new ProductForAudit(
            product.GetProperty("id").GetString() ?? productId,
            product.GetProperty("title").GetString() ?? "Untitled product",
            GetNullableString(product, "descriptionHtml") ?? "",
            images);
    }

    public async Task SaveAuditResultAsync(
        ShopifyContext context,
        string productId,
        ProductAuditResult result,
        CancellationToken cancellationToken)
    {
        var status = ToMetafieldStatus(result.Status);
        var issuesJson = JsonSerializer.Serialize(new
        {
            auditedAt = DateTimeOffset.UtcNow,
            issues = result.Issues,
        });

        const string mutation = """
            mutation AltTextAuditorSaveResult($metafields: [MetafieldsSetInput!]!) {
              metafieldsSet(metafields: $metafields) {
                metafields {
                  id
                  key
                  value
                }
                userErrors {
                  field
                  message
                }
              }
            }
            """;

        using var document = await shopify.SendAsync(
            context,
            mutation,
            new
            {
                metafields = new object[]
                {
                    new { ownerId = productId, @namespace = Namespace, key = "status", type = "single_line_text_field", value = status },
                    new { ownerId = productId, @namespace = Namespace, key = "issues_summary", type = "single_line_text_field", value = result.Summary },
                    new { ownerId = productId, @namespace = Namespace, key = "issues_json", type = "json", value = issuesJson },
                },
            },
            cancellationToken);

        var userErrors = document.RootElement
            .GetProperty("data")
            .GetProperty("metafieldsSet")
            .GetProperty("userErrors");

        if (userErrors.GetArrayLength() > 0)
        {
            throw new InvalidOperationException($"Shopify metafield errors: {userErrors}");
        }
    }

    private async Task<ProductListResponse> FetchProductPageAsync(
        ShopifyContext context,
        int? first,
        string? after,
        int? last,
        string? before,
        CancellationToken cancellationToken)
    {
        const string query = """
            query AltTextAuditorProducts($first: Int, $after: String, $last: Int, $before: String) {
              products(first: $first, after: $after, last: $last, before: $before) {
                edges {
                  cursor
                  node {
                    id
                    title
                    featuredImage {
                      url
                      altText
                    }
                    media(first: 1) {
                      nodes {
                        ... on MediaImage {
                          image {
                            url
                            altText
                          }
                        }
                      }
                    }
                    statusMetafield: metafield(namespace: "alt_text_auditor", key: "status") {
                      value
                    }
                    summaryMetafield: metafield(namespace: "alt_text_auditor", key: "issues_summary") {
                      value
                    }
                  }
                }
                pageInfo {
                  hasNextPage
                  hasPreviousPage
                  startCursor
                  endCursor
                }
              }
            }
            """;

        using var document = await shopify.SendAsync(context, query, new { first, after, last, before }, cancellationToken);
        var productsElement = document.RootElement.GetProperty("data").GetProperty("products");
        var products = new List<ProductSummary>();

        foreach (var edge in productsElement.GetProperty("edges").EnumerateArray())
        {
            var node = edge.GetProperty("node");
            var status = GetMetafieldValue(node, "statusMetafield") ?? "not_audited";
            var summary = GetMetafieldValue(node, "summaryMetafield") ?? "Not audited";
            products.Add(new ProductSummary(
                node.GetProperty("id").GetString() ?? "",
                node.GetProperty("title").GetString() ?? "Untitled product",
                GetProductImageUrl(node),
                status,
                summary));
        }

        var pageInfo = productsElement.GetProperty("pageInfo");
        return new ProductListResponse(
            products,
            new ProductPageInfo(
                pageInfo.GetProperty("hasNextPage").GetBoolean(),
                pageInfo.GetProperty("hasPreviousPage").GetBoolean(),
                GetNullableString(pageInfo, "startCursor"),
                GetNullableString(pageInfo, "endCursor")));
    }

    private static bool StatusMatches(string status, string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter) || filter == "all")
        {
            return true;
        }

        return string.Equals(status, filter, StringComparison.OrdinalIgnoreCase);
    }

    private static string ToMetafieldStatus(AuditStatus status) =>
        status switch
        {
            AuditStatus.Ok => "ok",
            AuditStatus.IssuesFound => "issues_found",
            _ => "not_audited",
        };

    private static string? GetProductImageUrl(JsonElement product)
    {
        if (!product.TryGetProperty("featuredImage", out var image) || image.ValueKind is JsonValueKind.Null)
        {
            return GetFirstMediaImageUrl(product);
        }

        return GetNullableString(image, "url");
    }

    private static string? GetFirstMediaImageUrl(JsonElement product)
    {
        if (!product.TryGetProperty("media", out var media) ||
            !media.TryGetProperty("nodes", out var nodes))
        {
            return null;
        }

        foreach (var node in nodes.EnumerateArray())
        {
            if (!node.TryGetProperty("image", out var image) || image.ValueKind is JsonValueKind.Null)
            {
                continue;
            }

            var url = GetNullableString(image, "url");
            if (!string.IsNullOrWhiteSpace(url))
            {
                return url;
            }
        }

        return null;
    }

    private static string? GetMetafieldValue(JsonElement product, string propertyName)
    {
        if (!product.TryGetProperty(propertyName, out var metafield) || metafield.ValueKind is JsonValueKind.Null)
        {
            return null;
        }

        return GetNullableString(metafield, "value");
    }

    private static string? GetNullableString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind is JsonValueKind.Null)
        {
            return null;
        }

        return property.GetString();
    }
}
