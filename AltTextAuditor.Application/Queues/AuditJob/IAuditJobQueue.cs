using AltTextAuditor.Application.Models;

namespace AltTextAuditor.Application.Queues.AuditJob;

public interface IAuditJobQueue
{
    ValueTask EnqueueAsync(AuditWorkItem workItem, CancellationToken cancellationToken);

    ValueTask<AuditWorkItem> DequeueAsync(CancellationToken cancellationToken);

    ValueTask CompleteAsync(AuditWorkItem workItem, CancellationToken cancellationToken);
}
