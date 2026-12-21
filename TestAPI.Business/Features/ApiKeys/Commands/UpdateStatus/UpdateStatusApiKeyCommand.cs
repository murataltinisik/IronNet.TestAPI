using System.Text.Json.Serialization;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.UpdateStatus;

[AuditLog(action: ActionLogType.Update)]
[CacheRemove("ApiKeys", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("ApiKeys.UpdateStatus")]
public class UpdateStatusApiKeyCommand : ICommand<UpdateStatusApiKeyResponse>, IAuditableRequest
{
    // The unique identifier of the API key record to update.
    public Guid Id { get; set; }

    // The new active/inactive status to apply to the API key.
    public bool IsActive { get; set; }
    
    [JsonIgnore]
    public object? PreviousState { get; set; }

    [JsonIgnore]
    public object? CurrentState { get; set; }
}