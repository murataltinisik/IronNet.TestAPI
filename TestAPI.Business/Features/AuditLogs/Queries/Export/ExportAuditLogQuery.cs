using IronNet.Core.Audit;
using IronNet.Core.Attributes;
using MediatR;

namespace TestAPI.Business.Features.AuditLogs.Queries.Export;

[AuditLog(action: ActionLogType.Export)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("AuditLogs.List")]
public class ExportAuditLogQuery : IRequest<ExportAuditLogResponse>;
