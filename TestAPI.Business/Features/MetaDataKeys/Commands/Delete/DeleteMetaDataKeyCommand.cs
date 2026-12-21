using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Delete;

/// <summary>
/// Soft-deletes the metadata key with the specified id.
/// </summary>
[AuditLog(action: ActionLogType.Delete)]
[CacheRemove("MetaDataKeys", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("MetaDataKey.Delete")]
public class DeleteMetaDataKeyCommand : ICommand<DeleteMetaDataKeyResponse>
{
    /// <summary>The unique identifier of the metadata key to delete.</summary>
    public Guid Id { get; set; }
}