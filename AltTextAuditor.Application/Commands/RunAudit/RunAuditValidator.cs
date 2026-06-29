using AltTextAuditor.Application.Models;
using FluentValidation;

namespace AltTextAuditor.Application.Handlers.RunAuditJob;

public class RunAuditValidator : AbstractValidator<RunAuditCommand>
{
    public RunAuditValidator()
    {
        RuleFor(command => command.WorkItem)
            .NotNull();

        RuleFor(command => command.WorkItem.JobId)
            .NotEmpty()
            .When(command => command.WorkItem is not null);

        RuleFor(command => command.WorkItem.ShopifyContext)
            .NotNull()
            .SetValidator(new ShopifyContextValidator())
            .When(command => command.WorkItem is not null);

        RuleFor(command => command.WorkItem.ProductIds)
            .NotNull()
            .Must(productIds => productIds.Any(productId => !string.IsNullOrWhiteSpace(productId)))
            .WithMessage("Audit job must contain at least one product id.")
            .When(command => command.WorkItem is not null);

        RuleForEach(command => command.WorkItem.ProductIds)
            .NotEmpty()
            .WithMessage("Product id cannot be empty.")
            .When(command => command.WorkItem is not null);

        RuleFor(command => command.ReportProgress)
            .NotNull();
    }
}
