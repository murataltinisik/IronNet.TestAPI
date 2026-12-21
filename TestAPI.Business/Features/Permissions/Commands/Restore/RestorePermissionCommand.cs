using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Restore;

[AuditLog(ActionLogType.Restore)]
[CacheRemove("Permissions", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Permissions.Restore")]
public class RestorePermissionCommand : ICommand<RestorePermissionResponse>
{
    // The unique identifier of the soft-deleted Permission to be restored.
    public Guid Id { get; set; }
}