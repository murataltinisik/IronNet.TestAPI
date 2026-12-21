using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserMetaDatas.Queries;

/// <summary>
/// What clients may filter and sort UserMetaDatas lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class UserMetaDataQueryFields
{
    public static readonly QueryFields<UserMetaData> Fields = new QueryFields<UserMetaData>()
        .Field("key", x => x.MetaDataKey.Key)
        .Field("value", x => x.Value)
        .Field("createdAt", x => x.CreatedAt);
}
