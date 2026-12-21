using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.Restore;

[AuditLog(action: ActionLogType.Restore)]
[CacheRemove("Users", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Users.Restore")]
public class RestoreUserCommand : ICommand<RestoreUserResponse>
{
    // The unique identifier of the soft-deleted user to be restored.
    public Guid Id { get; set; }
}