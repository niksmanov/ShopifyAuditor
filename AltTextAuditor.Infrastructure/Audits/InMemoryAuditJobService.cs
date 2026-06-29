using System.Collections.Concurrent;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Services.AuditJob;

namespace AltTextAuditor.Infrastructure.Audits;

public class InMemoryAuditJobService : IAuditJobService
{
    private readonly ConcurrentDictionary<string, AuditJobStatusResponse> jobs = new();

    public AuditJobStatusResponse Create(string jobId, int totalProducts)
    {
        var job = new AuditJobStatusResponse(jobId, "queued", totalProducts, 0, null);
        jobs[jobId] = job;
        return job;
    }

    public AuditJobStatusResponse? Get(string jobId) =>
        jobs.TryGetValue(jobId, out var job) ? job : null;

    public void MarkRunning(string jobId) =>
        Update(jobId, job => job with { Status = "running" });

    public void MarkProgress(string jobId, int completedProducts) =>
        Update(jobId, job => job with { CompletedProducts = completedProducts });

    public void MarkCompleted(string jobId) =>
        Update(jobId, job => job with { Status = "completed", CompletedProducts = job.TotalProducts });

    public void MarkFailed(string jobId, string error) =>
        Update(jobId, job => job with { Status = "failed", Error = error });

    private void Update(string jobId, Func<AuditJobStatusResponse, AuditJobStatusResponse> update)
    {
        if (jobs.TryGetValue(jobId, out var job))
        {
            jobs[jobId] = update(job);
        }
    }
}
