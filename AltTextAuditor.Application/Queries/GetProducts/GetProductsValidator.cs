using AltTextAuditor.Application.Models;
using FluentValidation;

namespace AltTextAuditor.Application.Queries.GetProducts;

public class GetProductsValidator : AbstractValidator<GetProductsQuery>
{
    private static readonly string[] AllowedStatusFilters =
    [
        "all",
        "not_audited",
        "ok",
        "issues_found",
    ];

    public GetProductsValidator()
    {
        RuleFor(query => query.Context)
            .NotNull()
            .SetValidator(new ShopifyContextValidator());

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(query => query.StatusFilter)
            .Must(status => string.IsNullOrWhiteSpace(status) || AllowedStatusFilters.Contains(status))
            .WithMessage("Status filter must be all, not_audited, ok, or issues_found.");

        RuleFor(query => query)
            .Must(query => string.IsNullOrWhiteSpace(query.After) || string.IsNullOrWhiteSpace(query.Before))
            .WithMessage("Use either after or before, not both.");
    }
}
