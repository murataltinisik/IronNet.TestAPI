using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.Delete;

[AuditLog(action: ActionLogType.Delete)]
[CacheRemove("Users", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Users.Delete")]
public class DeleteUserCommand : ICommand<DeleteUserResponse>
{
    // The unique identifier of the user to be deleted.
    public Guid Id { get; set; }
}