using AltTextAuditor.Application.Commands.StartAudit;
using AltTextAuditor.Application.Handlers.RunAuditJob;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queries.GetProducts;

namespace AltTextAuditor.Tests.Application.Validation;

public class CommandAndQueryValidatorTests
{
    [Fact]
    public void StartAuditValidator_WhenProductIdsAreEmpty_IsInvalid()
    {
        var validator = new StartAuditValidator();
        var command = new StartAuditCommand(
            new ShopifyContext("test-shop.myshopify.com", "token"),
            []);

        var result = validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.ErrorMessage == "Select at least one product to audit.");
    }

    [Fact]
    public void RunAuditValidator_WhenWorkItemIsValid_IsValid()
    {
        var validator = new RunAuditValidator();
        var command = new RunAuditCommand(
            new AuditWorkItem(
                "job-1",
                new ShopifyContext("test-shop.myshopify.com", "token"),
                ["product-1"]),
            _ => { });

        var result = validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void GetProductsValidator_WhenAfterAndBeforeAreBothSet_IsInvalid()
    {
        var validator = new GetProductsValidator();
        var query = new GetProductsQuery(
            new ShopifyContext("test-shop.myshopify.com", "token"),
            "ok",
            "after-cursor",
            "before-cursor",
            10);

        var result = validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.ErrorMessage == "Use either after or before, not both.");
    }

    [Fact]
    public void GetProductsValidator_WhenStatusFilterIsUnsupported_IsInvalid()
    {
        var validator = new GetProductsValidator();
        var query = new GetProductsQuery(
            new ShopifyContext("test-shop.myshopify.com", "token"),
            "archived",
            null,
            null,
            10);

        var result = validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.ErrorMessage == "Status filter must be all, not_audited, ok, or issues_found.");
    }
}
