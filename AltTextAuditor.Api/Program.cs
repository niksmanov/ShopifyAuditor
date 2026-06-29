using AltTextAuditor.Api.Controllers.Examples.Request;
using AltTextAuditor.Api.Helpers;
using AltTextAuditor.Application.Services.Shopify;
using AltTextAuditor.Infrastructure;
using AltTextAuditor.Infrastructure.Shopify;
using FluentValidation;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Filters;

var builder = WebApplication.CreateBuilder(args);
var corsAllowedOrigins = builder.Configuration
    .GetSection("AltTextAuditor:CorsAllowedOrigins")
    .Get<string[]>() ?? [];

if (!builder.Environment.IsDevelopment() &&
    string.IsNullOrWhiteSpace(builder.Configuration["AltTextAuditor:InternalApiKey"]))
{
    throw new InvalidOperationException("AltTextAuditor:InternalApiKey must be configured outside Development.");
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerExamplesFromAssemblyOf<StartAuditCommandExample>();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Alt Text Auditor API",
        Version = "v1",
        Description = "Backend API for loading Shopify products and running alt text audits.",
    });
    options.ExampleFilters();
    options.OperationFilter<ShopifyHeadersOperationFilter>();
});

builder.Services.AddDependencies(
    typeof(IShopifyGraphQlService).Assembly,
    typeof(ShopifyGraphQlService).Assembly);

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentCors", policy =>
    {
        policy
            .WithOrigins(corsAllowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new
        {
            message = "Validation failed.",
            errors = ex.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray()),
        });
    }
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Alt Text Auditor API v1");
        options.DocumentTitle = "Alt Text Auditor API";
    });
    app.UseCors("DevelopmentCors");
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.UseWhen(
    context =>
        context.Request.Path.StartsWithSegments("/api") &&
        !context.Request.Path.StartsWithSegments("/api/health"),
    branch =>
    {
        branch.UseMiddleware<ShopifyContextMiddleware>();
    });

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "AltTextAuditor.Api" }));
app.MapControllers();

app.Run();

public partial class Program
{
}
