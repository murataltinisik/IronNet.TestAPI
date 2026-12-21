using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Services.Abstractions;

/// <summary>
/// Manages the cached session/status entry of a user.
/// The auth middleware and the refresh flow read this entry instead of hitting the database,
/// so it must always reflect the user's current session and account state.
/// </summary>
public interface IUserSessionCacheService
{
    /// <summary>
    /// Creates or overwrites the user's session/status entry in the cache.
    /// The entry lives for the refresh token lifetime, so the session stays valid
    /// as long as the refresh token can be used; each refresh calls this again to extend it.
    /// </summary>
    /// <remarks>
    /// Call this after a successful login, registration, two-factor verification or token refresh.
    /// There is a single entry per user, so calling this replaces any previous session entry.
    /// </remarks>
    /// <param name="user">
    /// The authenticated user. Its current <c>IsActive</c> and <c>IsLocked</c> values are stored,
    /// so pass the latest state loaded from the database.
    /// </param>
    /// <param name="familyId">
    /// The refresh token family of the session. Must match the "fid" claim in the access token
    /// so logout can revoke the correct family.
    /// </param>
    /// <param name="loginHistoryId">
    /// The id of the login history record that started this session.
    /// On refresh, pass the existing id so the session stays linked to its original login.
    /// </param>
    /// <param name="cancellationToken">Token to cancel the cache operation.</param>
    Task SetAsync(User user, string familyId, Guid loginHistoryId, CancellationToken cancellationToken);
}