using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.ApiKeys.Commands.Regenerate;

[AuditLog(action: ActionLogType.Rotate)]
[CacheRemove("ApiKeys", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("ApiKeys.Regenerate")]
public class RegenerateApiKeyCommand : ICommand<RegenerateApiKeyResponse>
{
    // The unique identifier of the API key record to regenerate.
    public Guid Id { get; set; }

    // The verification code sent to the user's email to authorize the regeneration.
    public string Code { get; set; } = string.Empty;
}