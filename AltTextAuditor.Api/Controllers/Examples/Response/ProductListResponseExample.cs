using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queries.GetProducts;
using Swashbuckle.AspNetCore.Filters;

namespace AltTextAuditor.Api.Controllers.Examples.Response;

public class ProductListResponseExample : IExamplesProvider<ProductListResponse>
{
    public ProductListResponse GetExamples() =>
        new(
            [
                new ProductSummary(
                    "gid://shopify/Product/9147479652651",
                    "Organic Cotton T-Shirt",
                    "https://cdn.shopify.com/s/files/1/0000/0001/products/t-shirt.jpg",
                    "issues_found",
                    "2 missing alts"),
                new ProductSummary(
                    "gid://shopify/Product/9147479685419",
                    "Canvas Tote Bag",
                    "https://cdn.shopify.com/s/files/1/0000/0001/products/tote.jpg",
                    "ok",
                    "OK"),
            ],
            new ProductPageInfo(
                true,
                false,
                "eyJsYXN0X2lkIjo5MTQ3NDc5NjUyNjUxfQ==",
                "eyJsYXN0X2lkIjo5MTQ3NDc5Njg1NDE5fQ=="));
}

