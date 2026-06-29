namespace AltTextAuditor.Domain.Audits;

public record ProductAuditResult(
    AuditStatus Status,
    string Summary,
    IReadOnlyList<AuditIssue> Issues)
{
    public static ProductAuditResult FromIssues(IReadOnlyList<AuditIssue> issues)
    {
        var status = issues.Count == 0 ? AuditStatus.Ok : AuditStatus.IssuesFound;
        var summary = issues.Count switch
        {
            0 => "OK",
            1 => "1 missing alt",
            _ => $"{issues.Count} missing alts",
        };

        return new ProductAuditResult(status, summary, issues);
    }
}
