using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserRoles.Commands.Delete;

[AuditLog(action: ActionLogType.Revoke)]
[CacheRemove("UserRoles", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("UserRoles.Delete")]
public class DeleteUserRoleCommand : ICommand<DeleteUserRoleResponse>
{
    // The unique identifier of the user role assignment to be deleted.
    public Guid Id { get; set; }
}