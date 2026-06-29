using AltTextAuditor.Application.Models;
using MediatR;

namespace AltTextAuditor.Application.Handlers.RunAuditJob;

public record RunAuditCommand(
    AuditWorkItem WorkItem,
    Action<int> ReportProgress) : IRequest;

