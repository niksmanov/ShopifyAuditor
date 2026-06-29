using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queries.GetProducts;
using AltTextAuditor.Domain.Audits;
using AltTextAuditor.Domain.Products;

namespace AltTextAuditor.Application.Services.Product;

public interface IProductService
{
    Task<ProductListResponse> GetProductsAsync(
        ShopifyContext context,
        string? statusFilter,
        string? after,
        string? before,
        int pageSize,
        CancellationToken cancellationToken);

    Task<ProductForAudit> GetProductForAuditAsync(
        ShopifyContext context,
        string productId,
        CancellationToken cancellationToken);

    Task SaveAuditResultAsync(
        ShopifyContext context,
        string productId,
        ProductAuditResult result,
        CancellationToken cancellationToken);
}
