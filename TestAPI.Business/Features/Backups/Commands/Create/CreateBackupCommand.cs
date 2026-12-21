using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Backups.Commands.Create;

[AuditLog(ActionLogType.Create)]
[CacheRemove("Backups", true)]
[RequirePermission("Backups.Create")]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
public class CreateBackupCommand : ICommand<CreateBackupResponse>
{
    public string? FileName { get; set; }
}