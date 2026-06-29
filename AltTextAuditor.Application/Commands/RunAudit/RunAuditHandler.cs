using AltTextAuditor.Application.Services.Image;
using AltTextAuditor.Application.Services.Product;
using AltTextAuditor.Domain.Policies;
using MediatR;

namespace AltTextAuditor.Application.Handlers.RunAuditJob;

public class RunAuditHandler(
    IProductService productService,
    IDescriptionImageService descriptionImageParser,
    IAltTextAuditPolicy auditPolicy) : IRequestHandler<RunAuditCommand>
{
    public async Task Handle(RunAuditCommand request, CancellationToken cancellationToken)
    {
        var completed = 0;

        foreach (var productId in request.WorkItem.ProductIds)
        {
            var product = await productService.GetProductForAuditAsync(
                request.WorkItem.ShopifyContext,
                productId,
                cancellationToken);
            var descriptionImages = descriptionImageParser.Parse(product.DescriptionHtml);
            var result = auditPolicy.Audit(product, descriptionImages);

            await productService.SaveAuditResultAsync(
                request.WorkItem.ShopifyContext,
                productId,
                result,
                cancellationToken);

            completed++;
            request.ReportProgress(completed);
        }
    }
}
