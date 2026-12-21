using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Restore;

/// <summary>
/// Restores a previously soft-deleted metadata key by its id.
/// </summary>
[AuditLog(action: ActionLogType.Restore)]
[CacheRemove("MetaDataKeys", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("MetaDataKey.Restore")]
public class RestoreMetaDataKeyCommand : ICommand<RestoreMetaDataKeyResponse>
{
    /// <summary>The unique identifier of the metadata key to restore.</summary>
    public Guid Id { get; set; }
}