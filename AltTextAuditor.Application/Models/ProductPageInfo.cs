namespace AltTextAuditor.Application.Models;

public record ProductPageInfo(
    bool HasNextPage,
    bool HasPreviousPage,
    string? StartCursor,
    string? EndCursor);

