using AltTextAuditor.Domain.Audits;
using AltTextAuditor.Domain.Description;
using AltTextAuditor.Domain.Products;

namespace AltTextAuditor.Domain.Policies;

public interface IAltTextAuditPolicy
{
    ProductAuditResult Audit(ProductForAudit product, IReadOnlyList<DescriptionImage> descriptionImages);
}
