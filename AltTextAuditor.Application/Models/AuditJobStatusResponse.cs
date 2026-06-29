namespace AltTextAuditor.Application.Models;

public record AuditJobStatusResponse(
    string JobId,
    string Status,
    int TotalProducts,
    int CompletedProducts,
    string? Error);

