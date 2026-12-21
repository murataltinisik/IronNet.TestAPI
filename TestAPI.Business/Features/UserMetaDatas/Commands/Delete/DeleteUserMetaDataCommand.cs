using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.UserMetaDatas.Commands.Delete;

/// <summary>
/// Soft-deletes the user metadata entry with the specified id.
/// </summary>
[AuditLog(action: ActionLogType.Delete)]
[CacheRemove("UserMetaDatas", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("UserMetaDatas.Delete")]
public class DeleteUserMetaDataCommand : ICommand<DeleteUserMetaDataResponse>
{
    /// <summary>The unique identifier of the metadata entry to delete.</summary>
    public Guid Id { get; set; }
}