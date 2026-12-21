using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserRoles.Commands.Create;

[AuditLog(action: ActionLogType.Assign)]
[CacheRemove("UserRoles", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("UserRoles.Create")]
public class CreateUserRoleCommand : ICommand<CreateUserRoleResponse>
{
    // The ID of the user to assign the role to.
    public Guid UserId { get; set; }

    // The ID of the role to assign to the user.
    public Guid RoleId { get; set; }
}