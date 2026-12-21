using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.BlackListIps.Commands.Create;

[AuditLog(action: ActionLogType.Create)]
[CacheRemove("BlackListIps", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("BlackListIps.Create")]
public class CreateBlackListIpCommand : ICommand<CreateBlackListIpResponse>
{
    // The IP address to be added to the blacklist.
    public string IpAddress { get; set; } = string.Empty;

    // The reason for blacklisting this IP address.
    public string? Reason { get; set; }

    // The UTC datetime when this blacklist entry should automatically expire. Null means it never expires.
    public DateTime? ExpiresAt { get; set; }
}