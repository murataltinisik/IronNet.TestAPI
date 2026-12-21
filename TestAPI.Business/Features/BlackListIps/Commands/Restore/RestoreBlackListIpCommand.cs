using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.BlackListIps.Commands.Restore;

[AuditLog(action: ActionLogType.Restore)]
[CacheRemove("BlackListIps", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("BlackListIps.Restore")]
public class RestoreBlackListIpCommand : ICommand<RestoreBlackListIpResponse>
{
    // The unique identifier of the soft-deleted blacklisted IP record to be restored.
    public Guid Id { get; set; }
}