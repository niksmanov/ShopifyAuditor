namespace AltTextAuditor.Domain.Audits;

public record AuditIssue(
    string Source,
    string? ImageId,
    string? Url,
    string Message);

