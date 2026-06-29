namespace AltTextAuditor.Domain.Products;

public record ProductForAudit(
    string Id,
    string Title,
    string DescriptionHtml,
    IReadOnlyList<ProductImage> Images);
