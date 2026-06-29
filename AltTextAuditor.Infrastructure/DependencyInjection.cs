using AltTextAuditor.Application.Behaviors;
using AltTextAuditor.Application.Queues.AuditJob;
using AltTextAuditor.Application.Services.AuditJob;
using AltTextAuditor.Application.Services.Image;
using AltTextAuditor.Application.Services.Product;
using AltTextAuditor.Application.Services.Shopify;
using AltTextAuditor.Domain.Policies;
using AltTextAuditor.Infrastructure.Audits;
using AltTextAuditor.Infrastructure.Images;
using AltTextAuditor.Infrastructure.Queue;
using AltTextAuditor.Infrastructure.Shopify;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AltTextAuditor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddDependencies(this IServiceCollection services, params Assembly[] assemblies)
    {
        foreach (var assembly in assemblies)
        {
            services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
            services.AddValidatorsFromAssembly(assembly);
        }

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddHttpClient<IShopifyGraphQlService, ShopifyGraphQlService>();
        services.AddHostedService<AuditWorker>();

        services.AddSingleton<IAltTextAuditPolicy, AltTextAuditPolicy>();
        services.AddSingleton<IAuditJobService, InMemoryAuditJobService>();
        services.AddSingleton<IAuditJobQueue, AuditJobQueue>();
        services.AddSingleton<IProductService, ShopifyProductService>();
        services.AddSingleton<IDescriptionImageService, HtmlDescriptionImageService>();

        return services;
    }
}
