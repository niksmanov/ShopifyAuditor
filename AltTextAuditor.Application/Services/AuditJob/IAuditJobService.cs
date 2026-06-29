using AltTextAuditor.Application.Models;

namespace AltTextAuditor.Application.Services.AuditJob;

public interface IAuditJobService
{
    AuditJobStatusResponse Create(string jobId, int totalProducts);

    AuditJobStatusResponse? Get(string jobId);

    void MarkRunning(string jobId);

    void MarkProgress(string jobId, int completedProducts);

    void MarkCompleted(string jobId);

    void MarkFailed(string jobId, string error);
}

