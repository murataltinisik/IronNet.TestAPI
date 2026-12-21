using System.Security.Claims;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Services.Abstractions;

public interface IClaimsBuilderService
{
    /// <summary>
    /// Builds the full claims list for the given user, including identity fields,
    /// roles, permissions, and the refresh token family id ("fid" claim).
    /// Safe to call for new accounts — empty role/permission sets simply produce
    /// no extra claims.
    /// </summary>
    /// <param name="user">The user the token is issued for.</param>
    /// <param name="refreshTokenFamilyId">
    /// The refresh token family this access token belongs to. Pass a new family id
    /// on login/register/2FA, and the existing family id on refresh.
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task<IList<Claim>> BuildAsync(User user, string refreshTokenFamilyId, CancellationToken cancellationToken = default);
}