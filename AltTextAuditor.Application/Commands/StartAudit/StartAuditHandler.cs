using AltTextAuditor.Application.Commands.StartAudit;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queues.AuditJob;
using AltTextAuditor.Application.Services.AuditJob;
using MediatR;

namespace AltTextAuditor.Application.Handlers.StartAudit;

public class StartAuditHandler(IAuditJobQueue queue, IAuditJobService store)
    : IRequestHandler<StartAuditCommand, StartAuditResponse>
{
    public async Task<StartAuditResponse> Handle(StartAuditCommand request, CancellationToken cancellationToken)
    {
        var selectedProductIds = request.ProductIds
            .Where(productId => !string.IsNullOrWhiteSpace(productId))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (selectedProductIds.Length == 0)
        {
            throw new InvalidOperationException("Select at least one product to audit.");
        }

        var jobId = Guid.NewGuid().ToString("N");
        store.Create(jobId, selectedProductIds.Length);
        await queue.EnqueueAsync(new AuditWorkItem(jobId, request.Context, selectedProductIds), cancellationToken);

        return new StartAuditResponse(jobId, "Audit started");
    }
}
