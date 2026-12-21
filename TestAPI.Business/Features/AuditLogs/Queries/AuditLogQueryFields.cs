using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.AuditLogs.Queries;

/// <summary>
/// What clients may filter and sort AuditLogs lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class AuditLogQueryFields
{
    public static readonly QueryFields<AuditLog> Fields = new QueryFields<AuditLog>()
        .Field("userId", x => x.UserId, sort: false)
        .Field("entityName", x => x.EntityName)
        .Field("entityId", x => x.EntityId, sort: false)
        .Field("action", x => x.Action)
        .Field("commandName", x => x.CommandName)
        .Field("ipAddress", x => x.IpAddress)
        .Field("createdAt", x => x.CreatedAt);
}
