using AltTextAuditor.Application.Models;

namespace AltTextAuditor.Application.Queries.GetProducts;

public record ProductListResponse(
    IReadOnlyList<ProductSummary> Products,
    ProductPageInfo PageInfo);

