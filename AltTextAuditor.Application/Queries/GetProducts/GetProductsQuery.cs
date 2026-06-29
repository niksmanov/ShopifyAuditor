using AltTextAuditor.Application.Models;
using MediatR;

namespace AltTextAuditor.Application.Queries.GetProducts;

public record GetProductsQuery(
    ShopifyContext Context,
    string? StatusFilter,
    string? After,
    string? Before,
    int PageSize) : IRequest<ProductListResponse>;
