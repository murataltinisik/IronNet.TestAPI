using IronNet.Core.Audit;
using IronNet.Core.Attributes;
using MediatR;

namespace TestAPI.Business.Features.Logs.Queries.Export;

[AuditLog(action: ActionLogType.Export)]
[SkipRateLimit]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Logs.List")]
public class ExportLogQuery : IRequest<ExportLogResponse>;