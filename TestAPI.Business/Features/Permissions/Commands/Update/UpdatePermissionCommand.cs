using System.Text.Json.Serialization;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Permissions.Commands.Update;

[AuditLog(ActionLogType.Update)]
[CacheRemove("Permissions", true)]
[RequireRole("SUPER_ADMIN", "USER_MANAGER")]
[RequirePermission("Permissions.Update")]
public class UpdatePermissionCommand : ICommand<UpdatePermissionResponse>, IAuditableRequest
{
    // The unique identifier of the Permission to be updated.
    public Guid Id { get; set; }

    // The updated unique key identifier for the Permission.
    public string Key { get; set; } = string.Empty;

    // The updated human-readable description of the Permission.
    public string Description { get; set; } = string.Empty;
    
    [JsonIgnore]
    public object? PreviousState { get; set; }
    
    [JsonIgnore]
    public object? CurrentState { get; set; }
}