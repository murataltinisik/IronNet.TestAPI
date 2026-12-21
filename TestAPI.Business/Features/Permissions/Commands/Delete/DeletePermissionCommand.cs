using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Delete;

[AuditLog(ActionLogType.Delete)]
[CacheRemove("Permissions", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Permissions.Delete")]
public class DeletePermissionCommand : ICommand<DeletePermissionResponse>
{
    // The unique identifier of the Permission to be deleted.
    public Guid Id { get; set; }
}