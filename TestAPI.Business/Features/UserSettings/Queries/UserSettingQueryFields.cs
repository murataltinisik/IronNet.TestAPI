using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserSettings.Queries;

/// <summary>
/// What clients may filter and sort UserSettings lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class UserSettingQueryFields
{
    public static readonly QueryFields<UserSetting> Fields = new QueryFields<UserSetting>()
        .Field("userId", x => x.UserId, sort: false)
        .Field("key", x => x.Key)
        .Field("value", x => x.Value)
        .Field("createdAt", x => x.CreatedAt);
}
