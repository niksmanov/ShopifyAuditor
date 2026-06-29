using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AltTextAuditor.Application.Commands.StartAudit;
using AltTextAuditor.Application.Models;
using AltTextAuditor.IntegrationTests.Support;

namespace AltTextAuditor.IntegrationTests.Api;

public class AuditsEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task StartAudit_WhenRequestIsValid_ReturnsAcceptedAndStoresQueuedJob()
    {
        using var factory = new AltTextAuditorApiFactory();
        using var client = factory.CreateHttpsClient();
        AuditWorkItem? queuedWorkItem = null;

        factory.AuditJobQueue
            .Setup(x => x.EnqueueAsync(It.IsAny<AuditWorkItem>(), It.IsAny<CancellationToken>()))
            .Callback<AuditWorkItem, CancellationToken>((workItem, _) => queuedWorkItem = workItem)
            .Returns(ValueTask.CompletedTask);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/audits")
        {
            Content = JsonContent.Create(new[] { "gid://shopify/Product/1", "gid://shopify/Product/2" }),
        };
        ShopifyRequestHeaders.AddTo(request);

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
        var body = await response.Content.ReadFromJsonAsync<StartAuditResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.JobId.Should().NotBeNullOrWhiteSpace();
        body.Message.Should().Be("Audit started");
        queuedWorkItem.Should().NotBeNull();
        queuedWorkItem!.ProductIds.Should().Equal("gid://shopify/Product/1", "gid://shopify/Product/2");

        using var statusRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/audits/{body.JobId}");
        ShopifyRequestHeaders.AddTo(statusRequest);

        var statusResponse = await client.SendAsync(statusRequest);
        var status = await statusResponse.Content.ReadFromJsonAsync<AuditJobStatusResponse>(JsonOptions);

        statusResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        status.Should().NotBeNull();
        status!.Status.Should().Be("queued");
        status.TotalProducts.Should().Be(2);
        status.CompletedProducts.Should().Be(0);
    }

    [Fact]
    public async Task StartAudit_WhenNoProductsAreSelected_ReturnsValidationProblem()
    {
        using var factory = new AltTextAuditorApiFactory();
        using var client = factory.CreateHttpsClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/audits")
        {
            Content = JsonContent.Create(Array.Empty<string>()),
        };
        ShopifyRequestHeaders.AddTo(request);

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Validation failed.");
        body.Should().Contain("Select at least one product to audit.");
        factory.AuditJobQueue.Verify(
            x => x.EnqueueAsync(It.IsAny<AuditWorkItem>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
