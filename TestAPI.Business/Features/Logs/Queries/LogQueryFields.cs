using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Logs.Queries;

/// <summary>
/// What clients may filter and sort Logs lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class LogQueryFields
{
    public static readonly QueryFields<Log> Fields = new QueryFields<Log>()
        .Field("message", x => x.Message, sort: false)
        .Field("level", x => x.Level)
        .Field("userId", x => x.UserId, sort: false)
        .Field("ipAddress", x => x.IpAddress)
        .Field("requestPath", x => x.RequestPath)
        .Field("requestMethod", x => x.RequestMethod)
        .Field("responseStatusCode", x => x.ResponseStatusCode)
        .Field("executionTimeMs", x => x.ExecutionTimeMs)
        .Field("environment", x => x.Environment)
        .Field("correlationId", x => x.CorrelationId, sort: false)
        .Field("createdAt", x => x.CreatedAt);
}
