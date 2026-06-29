using AltTextAuditor.Application.Services.Product;
using MediatR;

namespace AltTextAuditor.Application.Queries.GetProducts;

public class GetProductsHandler(IProductService productService)
    : IRequestHandler<GetProductsQuery, ProductListResponse>
{
    public Task<ProductListResponse> Handle(GetProductsQuery request, CancellationToken cancellationToken) =>
        productService.GetProductsAsync(
            request.Context,
            request.StatusFilter,
            request.After,
            request.Before,
            request.PageSize,
            cancellationToken);
}
