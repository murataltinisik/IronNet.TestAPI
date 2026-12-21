using TestAPI.Entity;
using IronNet.Core.Caching;

namespace TestAPI.Business.DataAccess.Services.Abstractions;

/// <summary>
/// Manages user sessions stored in Redis: the per-user status entry used by the auth middleware
/// and the active session index used for listing.
/// </summary>
public interface ISessionService
{
    /// <summary>
    /// Starts a new session for the user. Writes the status entry and adds the user to the active session index.
    /// Call this after a successful login, registration or two-factor verification.
    /// </summary>
    /// <param name="user">The authenticated user.</param>
    /// <param name="loginHistoryId">The id of the login history record created for this session.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task StartAsync(User user, Guid loginHistoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the user's current session status entry.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The status entry, or <c>null</c> if the session has expired or been terminated.</returns>
    Task<UserStatusCacheEntry?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Refreshes an existing session. Updates the status entry with the user's current state,
    /// extends its expiration and updates the last activity time in the active session index.
    /// Call this when the refresh token is rotated.
    /// </summary>
    /// <param name="user">The user whose session is being refreshed.</param>
    /// <param name="loginHistoryId">The login history id of the existing session.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task RefreshAsync(User user, Guid loginHistoryId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ends the user's session. Removes both the status entry and the active session index entry.
    /// Subsequent requests and refresh attempts for this session will be rejected.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task EndAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a page of users with an active session, ordered by most recent activity first.
    /// Expired entries are removed from the index before the page is read.
    /// </summary>
    /// <param name="page">The page number, starting from 1.</param>
    /// <param name="size">The number of items per page.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The user ids on the requested page and the total number of active sessions.</returns>
    Task<(IReadOnlyList<Guid> UserIds, long TotalCount)> GetActiveUserIdsAsync(int page, int size, CancellationToken cancellationToken = default);
}