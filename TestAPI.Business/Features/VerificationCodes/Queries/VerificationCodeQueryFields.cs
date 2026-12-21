using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.VerificationCodes.Queries;

/// <summary>
/// What clients may filter and sort VerificationCodes lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class VerificationCodeQueryFields
{
    public static readonly QueryFields<VerificationCode> Fields = new QueryFields<VerificationCode>()
        .Field("userId", x => x.UserId, sort: false)
        .Field("userName", x => x.User!.Name)
        .Field("isUsed", x => x.IsUsed)
        .Field("expiration", x => x.Expiration)
        .Field("type", x => x.Type)
        .Field("createdAt", x => x.CreatedAt);
}
