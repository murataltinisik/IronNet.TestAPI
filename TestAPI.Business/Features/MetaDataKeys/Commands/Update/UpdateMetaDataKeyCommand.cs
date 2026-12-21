using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Update;

/// <summary>
/// Updates the key and description of an existing metadata key.
/// </summary>
[AuditLog(action: ActionLogType.Update)]
[CacheRemove("MetaDataKeys", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("MetaDataKey.Update")]
public class UpdateMetaDataKeyCommand : ICommand<UpdateMetaDataKeyResponse>
{
    /// <summary>The unique identifier of the metadata key to update.</summary>
    public Guid Id { get; set; }

    /// <summary>The new key identifier.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The new human-readable description.</summary>
    public string Description { get; set; } = string.Empty;
}