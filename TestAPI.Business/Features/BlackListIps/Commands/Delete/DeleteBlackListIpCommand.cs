using System.Windows.Input;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.BlackListIps.Commands.Delete;

[AuditLog(action: ActionLogType.Delete)]
[CacheRemove("BlackListIps", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("BlackListIps.Delete")]
public class DeleteBlackListIpCommand : ICommand<DeleteBlackListIpResponse>
{
    // The unique identifier of the blacklisted IP record to be deleted.
    public Guid Id { get; set; }
}