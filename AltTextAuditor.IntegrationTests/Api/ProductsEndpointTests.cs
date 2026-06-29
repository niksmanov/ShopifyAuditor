using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queries.GetProducts;
using AltTextAuditor.IntegrationTests.Support;

namespace AltTextAuditor.IntegrationTests.Api;

public class ProductsEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task GetProducts_WhenShopifyHeadersAreMissing_ReturnsBadRequest()
    {
        using var factory = new AltTextAuditorApiFactory();
        using var client = factory.CreateHttpsClient();

        var response = await client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Missing Shopify shop or access token headers.");
    }

    [Fact]
    public async Task GetProducts_WhenRequestIsValid_ReturnsProductListFromApplication()
    {
        using var factory = new AltTextAuditorApiFactory();
        using var client = factory.CreateHttpsClient();
        var expectedResponse = new ProductListResponse(
            [new ProductSummary("gid://shopify/Product/1", "T-shirt", "https://cdn.example.com/t-shirt.jpg", "ok", "OK")],
            new ProductPageInfo(false, false, null, null));

        factory.ProductService
            .Setup(x => x.GetProductsAsync(
                It.Is<ShopifyContext>(context =>
                    context.Shop == ShopifyRequestHeaders.Shop &&
                    context.AccessToken == ShopifyRequestHeaders.AccessToken),
                "ok",
                null,
                null,
                50,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/products?status=ok");
        ShopifyRequestHeaders.AddTo(request);

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<ProductListResponse>(JsonOptions);
        body.Should().BeEquivalentTo(expectedResponse);
        factory.ProductService.VerifyAll();
    }
}
