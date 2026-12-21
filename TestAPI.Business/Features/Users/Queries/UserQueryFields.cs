using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Queries;

/// <summary>
/// What clients may filter and sort Users lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class UserQueryFields
{
    public static readonly QueryFields<User> Fields = new QueryFields<User>()
        .Field("firstName", x => x.Name)
        .Field("lastName", x => x.Surname)
        .Field("username", x => x.Username)
        .Field("email", x => x.Email)
        .Field("emailConfirmed", x => x.IsEmailConfirmed)
        .Field("isActive", x => x.IsActive)
        .Field("isLocked", x => x.IsLocked)
        .Field("createdAt", x => x.CreatedAt)
        .Field("updatedAt", x => x.UpdatedAt);
}
