using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Roles.Commands.Create;

[AuditLog(ActionLogType.Create)]
[CacheRemove("Roles", true)]
[RequireRole("SUPER_ADMIN", "USER_MANAGER")]
[RequirePermission("Roles.Create")]
public class CreateRoleCommand : ICommand<CreateRoleResponse>
{
    // The unique key identifier for the role (e.g. "SUPER_ADMIN").
    public string Key { get; set; } = string.Empty;

    // A human-readable description of what this role grants access to.
    public string Description { get; set; } = string.Empty;
}