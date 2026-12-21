using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.LoginHistories.Queries;

/// <summary>
/// What clients may filter and sort LoginHistories lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class LoginHistoryQueryFields
{
    public static readonly QueryFields<LoginHistory> Fields = new QueryFields<LoginHistory>()
        .Field("identifier", x => x.Identifier)
        .Field("status", x => x.Status)
        .Field("ipAddress", x => x.IpAddress)
        .Field("deviceType", x => x.DeviceType)
        .Field("browser", x => x.Browser)
        .Field("operatingSystem", x => x.OperatingSystem)
        .Field("createdAt", x => x.CreatedAt);
}
