using FluentValidation;

namespace AltTextAuditor.Application.Models;

public class ShopifyContextValidator : AbstractValidator<ShopifyContext>
{
    public ShopifyContextValidator()
    {
        RuleFor(context => context.Shop)
            .NotEmpty()
            .Must(shop => !shop.Contains("://", StringComparison.Ordinal))
            .WithMessage("Shop must be a host name, not a full URL.");

        RuleFor(context => context.AccessToken)
            .NotEmpty();
    }
}
