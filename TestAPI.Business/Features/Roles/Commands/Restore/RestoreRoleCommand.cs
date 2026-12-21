using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Roles.Commands.Restore;

[AuditLog(ActionLogType.Restore)]
[CacheRemove("Roles", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Roles.Restore")]
public class RestoreRoleCommand : ICommand<RestoreRoleResponse>
{
    // The unique identifier of the soft-deleted role to be restored.
    public Guid Id { get; set; }
}