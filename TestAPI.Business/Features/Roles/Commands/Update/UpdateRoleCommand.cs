using System.Text.Json.Serialization;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Roles.Commands.Update;

[AuditLog(ActionLogType.Update)]
[CacheRemove("Roles", true)]
[RequireRole("SUPER_ADMIN", "USER_MANAGER")]
[RequirePermission("Roles.Update")]
public class UpdateRoleCommand : ICommand<UpdateRoleResponse>, IAuditableRequest
{
    // The unique identifier of the role to be updated.
    public Guid Id { get; set; }

    // The updated unique key identifier for the role.
    public string Key { get; set; } = string.Empty;

    // The updated human-readable description of the role.
    public string Description { get; set; } = string.Empty;
    
    [JsonIgnore]
    public object? PreviousState { get; set; }

    [JsonIgnore]
    public object? CurrentState { get; set; }
}