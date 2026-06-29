using AltTextAuditor.Domain.Audits;
using AltTextAuditor.Domain.Description;
using AltTextAuditor.Domain.Products;

namespace AltTextAuditor.Domain.Policies;

public class AltTextAuditPolicy : IAltTextAuditPolicy
{
    public ProductAuditResult Audit(ProductForAudit product, IReadOnlyList<DescriptionImage> descriptionImages)
    {
        var issues = new List<AuditIssue>();

        foreach (var image in product.Images)
        {
            if (string.IsNullOrWhiteSpace(image.AltText))
            {
                issues.Add(new AuditIssue(
                    "product_image",
                    image.Id,
                    image.Url,
                    "Product image is missing alt text."));
            }
        }

        foreach (var image in descriptionImages)
        {
            if (string.IsNullOrWhiteSpace(image.AltText))
            {
                issues.Add(new AuditIssue(
                    "description_image",
                    null,
                    image.Url,
                    "Description image is missing alt text."));
            }
        }

        return ProductAuditResult.FromIssues(issues);
    }
}
