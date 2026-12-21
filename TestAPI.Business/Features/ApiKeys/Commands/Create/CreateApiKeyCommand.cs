using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.Create;

[AuditLog(action: ActionLogType.Create)]
[CacheRemove("ApiKeys", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("ApiKeys.Create")]
public class CreateApiKeyCommand : ICommand<CreateApiKeyResponse>
{
    public string Name { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
}