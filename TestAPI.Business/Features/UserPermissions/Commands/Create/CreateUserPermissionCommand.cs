using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserPermissions.Commands.Create;

[AuditLog(action: ActionLogType.Assign)]
[CacheRemove("UserPermissions", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("UserPermissions.Create")]
public class CreateUserPermissionCommand : ICommand<CreateUserPermissionResponse>
{
    // The ID of the user to assign the Permission to.
    public Guid UserId { get; set; }

    // The ID of the Permission to assign to the user.
    public Guid PermissionId { get; set; }
}