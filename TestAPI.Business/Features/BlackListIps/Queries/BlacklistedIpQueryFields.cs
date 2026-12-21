using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.BlackListIps.Queries;

/// <summary>
/// What clients may filter and sort BlackListIps lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class BlacklistedIpQueryFields
{
    public static readonly QueryFields<BlacklistedIp> Fields = new QueryFields<BlacklistedIp>()
        .Field("ipAddress", x => x.IpAddress)
        .Field("reason", x => x.Reason)
        .Field("expiresAt", x => x.ExpiresAt)
        .Field("isActive", x => x.IsActive)
        .Field("isAutomatic", x => x.IsAutomatic)
        .Field("createdAt", x => x.CreatedAt)
        .Field("updatedAt", x => x.UpdatedAt);
}
