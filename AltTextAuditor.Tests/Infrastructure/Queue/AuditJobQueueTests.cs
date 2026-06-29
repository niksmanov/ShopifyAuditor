using AltTextAuditor.Application.Models;
using AltTextAuditor.Infrastructure.Queue;

namespace AltTextAuditor.Tests.Infrastructure.Queue;

public class AuditJobQueueTests
{
    [Fact]
    public async Task DequeueAsync_ReturnsEnqueuedWorkItem()
    {
        var queue = new AuditJobQueue();
        var workItem = new AuditWorkItem(
            "job-1",
            new ShopifyContext("test-shop.myshopify.com", "token"),
            ["product-1"]);

        await queue.EnqueueAsync(workItem, CancellationToken.None);

        var dequeued = await queue.DequeueAsync(CancellationToken.None);

        dequeued.Should().Be(workItem);
    }
}
