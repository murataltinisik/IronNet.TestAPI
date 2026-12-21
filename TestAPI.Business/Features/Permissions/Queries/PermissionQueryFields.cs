using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Queries;

/// <summary>
/// What clients may filter and sort Permissions lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class PermissionQueryFields
{
    public static readonly QueryFields<Permission> Fields = new QueryFields<Permission>()
        .Field("key", x => x.Key)
        .Field("description", x => x.Description)
        .Field("createdAt", x => x.CreatedAt)
        .Field("updatedAt", x => x.UpdatedAt);
}
