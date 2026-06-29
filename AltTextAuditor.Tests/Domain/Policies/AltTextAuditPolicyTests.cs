using AltTextAuditor.Domain.Audits;
using AltTextAuditor.Domain.Description;
using AltTextAuditor.Domain.Policies;
using AltTextAuditor.Domain.Products;

namespace AltTextAuditor.Tests.Domain.Policies;

public class AltTextAuditPolicyTests
{
    private readonly AltTextAuditPolicy policy = new();

    [Fact]
    public void Audit_WhenAllImagesHaveAltText_ReturnsOkResult()
    {
        var product = new ProductForAudit(
            "gid://shopify/Product/1",
            "Green shirt",
            "<p>Nice shirt</p>",
            [new ProductImage("media-1", "https://cdn.example.com/product.jpg", "Green shirt front")]);

        var result = policy.Audit(
            product,
            [new DescriptionImage("https://cdn.example.com/detail.jpg", "Fabric detail")]);

        result.Status.Should().Be(AuditStatus.Ok);
        result.Summary.Should().Be("OK");
        result.Issues.Should().BeEmpty();
    }

    [Fact]
    public void Audit_WhenProductAndDescriptionImagesAreMissingAltText_ReturnsIssuesFound()
    {
        var product = new ProductForAudit(
            "gid://shopify/Product/1",
            "Green shirt",
            "<p><img src=\"https://cdn.example.com/detail.jpg\"></p>",
            [
                new ProductImage("media-1", "https://cdn.example.com/product.jpg", ""),
                new ProductImage("media-2", "https://cdn.example.com/back.jpg", "Back view"),
            ]);

        var result = policy.Audit(
            product,
            [new DescriptionImage("https://cdn.example.com/detail.jpg", null)]);

        result.Status.Should().Be(AuditStatus.IssuesFound);
        result.Summary.Should().Be("2 missing alts");
        result.Issues.Should().BeEquivalentTo(
            [
                new AuditIssue(
                    "product_image",
                    "media-1",
                    "https://cdn.example.com/product.jpg",
                    "Product image is missing alt text."),
                new AuditIssue(
                    "description_image",
                    null,
                    "https://cdn.example.com/detail.jpg",
                    "Description image is missing alt text."),
            ]);
    }
}
