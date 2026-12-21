using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.UserMetaDatas.Commands.Create;

/// <summary>
/// Creates a new metadata entry for the specified user with the given key and value.
/// Each user may hold at most one entry per metadata key.
/// </summary>
[AuditLog(action: ActionLogType.Create)]
[CacheRemove("UserMetaDatas", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("UserMetaDatas.Create")]
public class CreateUserMetaDataCommand : ICommand<CreateUserMetaDataResponse>
{
    /// <summary>The id of the user this metadata belongs to.</summary>
    public Guid UserId { get; set; }

    /// <summary>The id of the metadata key defining what this value represents.</summary>
    public Guid MetaDataKeyId { get; set; }

    /// <summary>The metadata value, stored as a plain string or serialized JSON.</summary>
    public string Value { get; set; } = string.Empty;
}