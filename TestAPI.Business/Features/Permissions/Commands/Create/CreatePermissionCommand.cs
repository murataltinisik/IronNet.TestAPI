using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Create;

[AuditLog(ActionLogType.Create)]
[CacheRemove("Permissions", true)]
[RequireRole("SUPER_ADMIN", "USER_MANAGER")]
[RequirePermission("Permissions.Create")]
public class CreatePermissionCommand : ICommand<CreatePermissionResponse>
{
    // The unique key identifier for the Permission (e.g. "SUPER_ADMIN").
    public string Key { get; set; } = string.Empty;

    // A human-readable description of what this Permission grants access to.
    public string Description { get; set; } = string.Empty;
}