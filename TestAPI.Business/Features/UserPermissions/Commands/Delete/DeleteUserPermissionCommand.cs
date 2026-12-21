using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserPermissions.Commands.Delete;

[AuditLog(action: ActionLogType.Revoke)]
[CacheRemove("UserPermissions", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("UserPermissions.Delete")]
public class DeleteUserPermissionCommand : ICommand<DeleteUserPermissionResponse>
{
    // The unique identifier of the user Permission assignment to be deleted.
    public Guid Id { get; set; }
}