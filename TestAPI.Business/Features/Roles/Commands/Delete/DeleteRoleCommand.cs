using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Roles.Commands.Delete;

[AuditLog(ActionLogType.Delete)]
[CacheRemove("Roles", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Roles.Delete")]
public class DeleteRoleCommand : ICommand<DeleteRoleResponse>
{
    // The unique identifier of the role to be deleted.
    public Guid Id { get; set; }
}