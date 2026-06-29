using System.Threading.Channels;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queues.AuditJob;

namespace AltTextAuditor.Infrastructure.Queue;

public class AuditJobQueue : IAuditJobQueue
{
    private readonly Channel<AuditWorkItem> queue = Channel.CreateUnbounded<AuditWorkItem>();

    public ValueTask EnqueueAsync(AuditWorkItem workItem, CancellationToken cancellationToken) =>
        queue.Writer.WriteAsync(workItem, cancellationToken);

    public ValueTask<AuditWorkItem> DequeueAsync(CancellationToken cancellationToken) =>
        queue.Reader.ReadAsync(cancellationToken);

    public ValueTask CompleteAsync(AuditWorkItem workItem, CancellationToken cancellationToken) =>
        ValueTask.CompletedTask;
}
