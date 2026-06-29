using AltTextAuditor.Application.Handlers.RunAuditJob;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Services.Image;
using AltTextAuditor.Application.Services.Product;
using AltTextAuditor.Domain.Audits;
using AltTextAuditor.Domain.Description;
using AltTextAuditor.Domain.Policies;
using AltTextAuditor.Domain.Products;

namespace AltTextAuditor.Tests.Application.Commands.RunAudit;

public class RunAuditHandlerTests
{
    [Fact]
    public async Task Handle_AuditsEachProductAndReportsProgress()
    {
        var productService = new Mock<IProductService>();
        var imageParser = new Mock<IDescriptionImageService>();
        var auditPolicy = new Mock<IAltTextAuditPolicy>();
        var context = new ShopifyContext("test-shop.myshopify.com", "token");
        var result = ProductAuditResult.FromIssues([]);
        var progress = new List<int>();

        productService
            .Setup(x => x.GetProductForAuditAsync(context, It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ShopifyContext _, string productId, CancellationToken _) =>
                new ProductForAudit(productId, "Product", "<p><img src=\"detail.jpg\"></p>", []));

        imageParser
            .Setup(x => x.Parse(It.IsAny<string>()))
            .Returns([new DescriptionImage("detail.jpg", "Detail")]);

        auditPolicy
            .Setup(x => x.Audit(It.IsAny<ProductForAudit>(), It.IsAny<IReadOnlyList<DescriptionImage>>()))
            .Returns(result);

        var handler = new RunAuditHandler(productService.Object, imageParser.Object, auditPolicy.Object);
        var command = new RunAuditCommand(
            new AuditWorkItem("job-1", context, ["product-1", "product-2"]),
            completed => progress.Add(completed));

        await handler.Handle(command, CancellationToken.None);

        productService.Verify(
            x => x.GetProductForAuditAsync(context, It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
        productService.Verify(
            x => x.SaveAuditResultAsync(context, It.IsAny<string>(), result, It.IsAny<CancellationToken>()),
            Times.Exactly(2));
        imageParser.Verify(x => x.Parse("<p><img src=\"detail.jpg\"></p>"), Times.Exactly(2));
        auditPolicy.Verify(
            x => x.Audit(It.IsAny<ProductForAudit>(), It.IsAny<IReadOnlyList<DescriptionImage>>()),
            Times.Exactly(2));
        progress.Should().Equal(1, 2);
    }
}
