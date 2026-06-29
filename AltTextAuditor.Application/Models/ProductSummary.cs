namespace AltTextAuditor.Application.Models;

public record ProductSummary(
    string Id,
    string Title,
    string? ImageUrl,
    string Status,
    string Issues);

