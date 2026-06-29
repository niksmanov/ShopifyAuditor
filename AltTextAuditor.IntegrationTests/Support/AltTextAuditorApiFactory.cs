using AltTextAuditor.Application.Queues.AuditJob;
using AltTextAuditor.Application.Services.AuditJob;
using AltTextAuditor.Application.Services.Product;
using AltTextAuditor.Infrastructure.Audits;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace AltTextAuditor.IntegrationTests.Support;

public sealed class AltTextAuditorApiFactory : WebApplicationFactory<Program>
{
    public Mock<IProductService> ProductService { get; } = new();

    public Mock<IAuditJobQueue> AuditJobQueue { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IHostedService>();
            services.RemoveAll<IProductService>();
            services.RemoveAll<IAuditJobQueue>();
            services.RemoveAll<IAuditJobService>();

            services.AddSingleton(ProductService.Object);
            services.AddSingleton(AuditJobQueue.Object);
            services.AddSingleton<IAuditJobService, InMemoryAuditJobService>();
        });
    }

    public HttpClient CreateHttpsClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        });
}
