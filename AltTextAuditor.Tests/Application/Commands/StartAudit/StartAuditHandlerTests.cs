using AltTextAuditor.Application.Commands.StartAudit;
using AltTextAuditor.Application.Handlers.StartAudit;
using AltTextAuditor.Application.Models;
using AltTextAuditor.Application.Queues.AuditJob;
using AltTextAuditor.Application.Services.AuditJob;

namespace AltTextAuditor.Tests.Application.Commands.StartAudit;

public class StartAuditHandlerTests
{
    [Fact]
    public async Task Handle_WhenProductIdsContainDuplicatesAndEmptyValues_CreatesJobForDistinctValidIds()
    {
        var queue = new Mock<IAuditJobQueue>();
        var store = new Mock<IAuditJobService>();
        AuditWorkItem? queuedWorkItem = null;

        queue
            .Setup(x => x.EnqueueAsync(It.IsAny<AuditWorkItem>(), It.IsAny<CancellationToken>()))
            .Callback<AuditWorkItem, CancellationToken>((workItem, _) => queuedWorkItem = workItem)
            .Returns(ValueTask.CompletedTask);

        var handler = new StartAuditHandler(queue.Object, store.Object);
        var context = new ShopifyContext("test-shop.myshopify.com", "token");
        var command = new StartAuditCommand(
            context,
            ["gid://shopify/Product/1", "", "gid://shopify/Product/1", "gid://shopify/Product/2"]);

        var response = await handler.Handle(command, CancellationToken.None);

        response.Message.Should().Be("Audit started");
        response.JobId.Should().NotBeNullOrWhiteSpace();
        queuedWorkItem.Should().NotBeNull();
        queuedWorkItem!.JobId.Should().Be(response.JobId);
        queuedWorkItem.ShopifyContext.Should().Be(context);
        queuedWorkItem.ProductIds.Should().Equal("gid://shopify/Product/1", "gid://shopify/Product/2");

        store.Verify(x => x.Create(response.JobId, 2), Times.Once);
        queue.Verify(x => x.EnqueueAsync(It.IsAny<AuditWorkItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNoValidProductIds_ThrowsInvalidOperationException()
    {
        var handler = new StartAuditHandler(
            Mock.Of<IAuditJobQueue>(),
            Mock.Of<IAuditJobService>());
        var command = new StartAuditCommand(
            new ShopifyContext("test-shop.myshopify.com", "token"),
            ["", " "]);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Select at least one product to audit.");
    }
}
