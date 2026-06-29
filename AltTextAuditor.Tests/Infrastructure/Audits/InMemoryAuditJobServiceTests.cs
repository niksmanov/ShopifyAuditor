using AltTextAuditor.Infrastructure.Audits;

namespace AltTextAuditor.Tests.Infrastructure.Audits;

public class InMemoryAuditJobServiceTests
{
    [Fact]
    public void StatusMethods_UpdateJobState()
    {
        var service = new InMemoryAuditJobService();

        service.Create("job-1", 3);
        service.MarkRunning("job-1");
        service.MarkProgress("job-1", 2);

        var runningJob = service.Get("job-1");
        runningJob.Should().NotBeNull();
        runningJob!.Status.Should().Be("running");
        runningJob.CompletedProducts.Should().Be(2);

        service.MarkCompleted("job-1");

        var completedJob = service.Get("job-1");
        completedJob.Should().NotBeNull();
        completedJob!.Status.Should().Be("completed");
        completedJob.CompletedProducts.Should().Be(3);
    }

    [Fact]
    public void MarkFailed_StoresFailureMessage()
    {
        var service = new InMemoryAuditJobService();

        service.Create("job-1", 1);
        service.MarkFailed("job-1", "Shopify error");

        var job = service.Get("job-1");

        job.Should().NotBeNull();
        job!.Status.Should().Be("failed");
        job.Error.Should().Be("Shopify error");
    }
}
