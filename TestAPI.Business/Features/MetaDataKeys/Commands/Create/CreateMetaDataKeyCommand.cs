using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Create;

/// <summary>
/// Creates a new metadata key definition that can be assigned to users.
/// </summary>
[AuditLog(action: ActionLogType.Create)]
[CacheRemove("MetaDataKeys", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("MetaDataKey.Create")]
public class CreateMetaDataKeyCommand : ICommand<CreateMetaDataKeyResponse>
{
    /// <summary>The unique key identifier (e.g. "profile_picture_url").</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>A human-readable description of what this key represents.</summary>
    public string Description { get; set; } = string.Empty;
}