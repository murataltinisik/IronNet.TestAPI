using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.ApiKeys.Queries;

/// <summary>
/// What clients may filter and sort ApiKeys lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class ApiKeyQueryFields
{
    public static readonly QueryFields<ApiKey> Fields = new QueryFields<ApiKey>()
        .Field("name", x => x.Name)
        .Field("isActive", x => x.IsActive)
        .Field("expiresAt", x => x.ExpiresAt)
        .Field("lastUsedAt", x => x.LastUsedAt)
        .Field("createdById", x => x.CreatedById, sort: false)
        .Field("createdAt", x => x.CreatedAt)
        .Field("updatedAt", x => x.UpdatedAt);
}
