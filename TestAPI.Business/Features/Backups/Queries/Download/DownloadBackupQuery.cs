using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using MediatR;

namespace TestAPI.Business.Features.Backups.Queries.Download;

[AuditLog(ActionLogType.Download)]
[RequirePermission("Backups.Download")]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
public class DownloadBackupQuery : IRequest<DownloadBackupResponse>
{
    public Guid Id { get; set; }   
}