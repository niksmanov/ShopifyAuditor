using AltTextAuditor.Application.Handlers.RunAuditJob;
using AltTextAuditor.Application.Queues.AuditJob;
using AltTextAuditor.Application.Services.AuditJob;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace AltTextAuditor.Infrastructure.Audits;

public class AuditWorker(
    IAuditJobQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<AuditWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var workItem = await queue.DequeueAsync(stoppingToken);

            try
            {
                using var scope = scopeFactory.CreateScope();
                var store = scope.ServiceProvider.GetRequiredService<IAuditJobService>();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                store.MarkRunning(workItem.JobId);
                await mediator.Send(
                    new RunAuditCommand(
                        workItem,
                        completed => store.MarkProgress(workItem.JobId, completed)),
                    stoppingToken);
                store.MarkCompleted(workItem.JobId);
                await queue.CompleteAsync(workItem, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Audit job {JobId} failed.", workItem.JobId);
                using var scope = scopeFactory.CreateScope();
                var store = scope.ServiceProvider.GetRequiredService<IAuditJobService>();
                store.MarkFailed(workItem.JobId, ex.Message);
                await queue.CompleteAsync(workItem, stoppingToken);
            }
        }
    }
}
