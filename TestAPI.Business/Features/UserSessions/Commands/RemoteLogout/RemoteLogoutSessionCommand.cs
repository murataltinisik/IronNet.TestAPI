using IronNet.Core.Audit;
using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserSessions.Commands.RemoteLogout;

[CacheRemove("UserSessions", true)]
[AuditLog(action: ActionLogType.RemoteLogout)]
[RequireRole("SUPER_ADMIN", "USER_MANAGER")]
[RequirePermission("Sessions.RemoteLogout")]
public class RemoteLogoutSessionCommand : ICommand<RemoteLogoutSessionResponse>
{
    public Guid HistoryId { get; set; }    
}