using AltTextAuditor.Application.Models;
using FluentValidation;

namespace AltTextAuditor.Application.Commands.StartAudit;

public class StartAuditValidator : AbstractValidator<StartAuditCommand>
{
    public StartAuditValidator()
    {
        RuleFor(command => command.Context)
            .NotNull()
            .SetValidator(new ShopifyContextValidator());

        RuleFor(command => command.ProductIds)
            .NotNull()
            .Must(productIds => productIds.Any(productId => !string.IsNullOrWhiteSpace(productId)))
            .WithMessage("Select at least one product to audit.");

        RuleForEach(command => command.ProductIds)
            .NotEmpty()
            .WithMessage("Product id cannot be empty.");
    }
}
