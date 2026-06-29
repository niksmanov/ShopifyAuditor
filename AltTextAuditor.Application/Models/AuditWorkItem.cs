namespace AltTextAuditor.Application.Models;

public record AuditWorkItem(
    string JobId,
    ShopifyContext ShopifyContext,
    IReadOnlyList<string> ProductIds);

