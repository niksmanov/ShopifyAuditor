using AltTextAuditor.Application.Models;
using MediatR;

namespace AltTextAuditor.Application.Commands.StartAudit;

public record StartAuditCommand(
    ShopifyContext Context,
    IReadOnlyList<string> ProductIds) : IRequest<StartAuditResponse>;
