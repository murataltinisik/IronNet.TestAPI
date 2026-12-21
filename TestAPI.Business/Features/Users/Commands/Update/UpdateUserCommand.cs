using System.Text.Json.Serialization;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.Update;

[AuditLog(action: ActionLogType.Update)]
[CacheRemove("Users", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("Users.Update")]
public class UpdateUserCommand : ICommand<UpdateUserResponse>, IAuditableRequest
{
    // The unique identifier of the user to be updated.
    public Guid Id { get; set; }

    // The updated first name of the user.
    public string Name { get; set; } = string.Empty;

    // The updated last name of the user.
    public string Surname { get; set; } = string.Empty;

    // The updated username of the user.
    public string Username { get; set; } = string.Empty;
    
    [JsonIgnore]
    public object? PreviousState { get; set; }

    [JsonIgnore]
    public object? CurrentState { get; set; }
}