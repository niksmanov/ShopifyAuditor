using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queries.GetProducts;
using AltTextAuditor.Application.Services.Product;

namespace AltTextAuditor.Tests.Application.Queries.GetProducts;

public class GetProductsHandlerTests
{
    [Fact]
    public async Task Handle_ForwardsQueryToProductService()
    {
        var productService = new Mock<IProductService>();
        var context = new ShopifyContext("test-shop.myshopify.com", "token");
        var expectedResponse = new ProductListResponse(
            [new ProductSummary("product-1", "Hat", "https://cdn.example.com/hat.jpg", "ok", "OK")],
            new ProductPageInfo(true, false, "start", "end"));

        productService
            .Setup(x => x.GetProductsAsync(
                context,
                "ok",
                "after-cursor",
                null,
                10,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        var handler = new GetProductsHandler(productService.Object);
        var query = new GetProductsQuery(context, "ok", "after-cursor", null, 10);

        var response = await handler.Handle(query, CancellationToken.None);

        response.Should().BeSameAs(expectedResponse);
        productService.VerifyAll();
    }
}
