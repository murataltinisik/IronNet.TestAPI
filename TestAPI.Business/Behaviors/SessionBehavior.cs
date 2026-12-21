using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserSessions.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Behaviors;

/// <summary>
/// MediatR pipeline behavior that verifies the session behind an authenticated
/// request is still alive before the request is allowed to proceed.
/// </summary>
/// <remarks>
/// <para>
/// <b>Why this exists:</b> a JWT is self-contained — once issued, it stays valid
/// until it expires, regardless of what happens on the server. That makes it
/// impossible to "log out" a device by invalidating the token itself. This
/// behavior closes that gap by tying every authenticated request to server-side
/// session state held in Redis. When a session is terminated remotely
/// (RemoteLogout), its cache entry is removed, and the very next request
/// carrying that session's token is rejected here — even though the token's
/// signature and expiry are still perfectly valid.
/// </para>
/// <para>
/// <b>Pipeline position:</b> registered immediately after
/// <c>UserVerificationBehavior</c>, which itself runs right after
/// <c>AuthorizationBehavior</c>. The order matters:
/// <list type="number">
///   <item><c>AuthorizationBehavior</c> — is the token valid and authorized?</item>
///   <item><c>UserVerificationBehavior</c> — is the account still active and unlocked?</item>
///   <item><c>SessionBehavior</c> — is this specific session still open?</item>
/// </list>
/// Rejecting here, before XSS/SQL guards, validation, caching, auditing and the
/// transaction, means a terminated session never costs a database write, never
/// populates a cache entry, and never produces an audit record for an action
/// the user was no longer entitled to perform.
/// </para>
/// <para>
/// <b>Why it lives in TestAPI, not IronNet:</b> the session is linked to this
/// project's own <see cref="LoginHistory"/> entity. IronNet has no knowledge of
/// that entity, so this behavior belongs to the application layer alongside
/// other project-specific behaviors such as <c>AuditBehavior</c>.
/// </para>
/// <para>
/// <b>Generic constraint:</b> deliberately <c>where TRequest : notnull</c> with
/// no constraint on <typeparamref name="TResponse"/>. Commands that return
/// nothing resolve <typeparamref name="TResponse"/> to MediatR's <c>Unit</c>,
/// which is a struct. A <c>where TResponse : class</c> constraint would cause
/// the DI container to silently skip this behavior for every such command —
/// meaning a terminated session could still execute deletes and updates
/// without any error being raised.
/// </para>
/// </remarks>
/// <typeparam name="TRequest">The MediatR request type flowing through the pipeline.</typeparam>
/// <typeparam name="TResponse">The response type produced by the request's handler.</typeparam>
public class SessionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    // Redis-backed cache. Holds the per-user status entry written at login,
    // which carries the LoginHistoryId of the session being validated.
    private readonly ICacheService _cacheService;

    // Exposes the claims of the current HTTP request's principal (authentication
    // state and user id). Populated by the JWT bearer middleware.
    private readonly ICurrentUserService _currentUserService;

    // Resolves exception messages in the request's culture, so the client
    // receives the "session terminated" message in the user's language.
    private readonly ILocalizationService _localizationService;

    // Used to confirm that the LoginHistory record the session points to
    // still exists in the database.
    private readonly ILoginHistoryRepository _loginHistoryRepository;

    public SessionBehavior(
        ICacheService cacheService,
        ICurrentUserService currentUserService,
        ILocalizationService localizationService,
        ILoginHistoryRepository loginHistoryRepository)
    {
        _cacheService = cacheService;
        _currentUserService = currentUserService;
        _localizationService = localizationService;
        _loginHistoryRepository = loginHistoryRepository;
    }

    /// <summary>
    /// Validates the current session and either passes the request down the
    /// pipeline or rejects it with <see cref="SessionTerminatedException"/>.
    /// </summary>
    /// <exception cref="SessionTerminatedException">
    /// Thrown (mapped to HTTP 401) when the user id claim is malformed, the
    /// session's cache entry no longer exists, or the LoginHistory record it
    /// references has been removed. All three cases deliberately surface as the
    /// same exception: the client's correct reaction is identical (discard
    /// tokens, return to login), and distinguishing them would leak details
    /// about server-side session state.
    /// </exception>
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // ── Step 1: Skip anonymous requests ─────────────────────────────────────
        // Login, register, password reset and token refresh are called without
        // an authenticated principal, so there is no session to check yet.
        // Requests authenticated via API key ([AllowApiKey]) are not tied to a
        // user session either; if ICurrentUserService reports them as
        // authenticated, they must be excluded here as well.
        if (!_currentUserService.IsAuthenticated)
            return await next(cancellationToken);

        // ── Step 2: Resolve the user id from the token ──────────────────────────
        // An authenticated principal without a parseable user id indicates a
        // malformed or foreign token. Rather than continuing with Guid.Empty
        // (which would look up a non-existent cache key and fail later in a less
        // obvious way), the request is rejected immediately.
        if (!Guid.TryParse(_currentUserService.UserId, out Guid userId))
            throw new SessionTerminatedException(_localizationService.Translate("Exceptions.UserSessions.SessionTerminated"));

        // ── Step 3: Read the session state from Redis ───────────────────────────
        // The entry is written by the login handler (and must also be written by
        // TwoFactorVerify, since 2FA users receive their tokens there instead).
        // RemoteLogout removes it; that removal is what terminates the session.
        string cacheKey = IronNet.Core.Caching.CacheKeys.User(userId);

        UserStatusCacheEntry? data =
            await _cacheService.GetAsync<UserStatusCacheEntry>(cacheKey, cancellationToken: cancellationToken);

        // A missing entry means one of two things — the session was terminated
        // remotely, or the entry's TTL ran out. Either way, the token in hand no
        // longer represents a live session and must not be honoured.
        if (data is null)
            throw new SessionTerminatedException(_localizationService.Translate("Exceptions.UserSessions.SessionTerminated"));

        // ── Step 4: Confirm the referenced login record exists ──────────────────
        // The cache entry points to the LoginHistory row created when this
        // session was opened. If that row is gone (deleted by an admin, purged
        // by a retention job), the session has no valid origin and is rejected.
        LoginHistory? loginHistory =
            await _loginHistoryRepository.GetByIdAsync(data.LoginHistoryId, cancellationToken: cancellationToken);

        if (loginHistory is null)
            throw new SessionTerminatedException(_localizationService.Translate("Exceptions.UserSessions.SessionTerminated"));

        // ── Step 5: Session is alive — continue down the pipeline ───────────────
        return await next(cancellationToken);
    }
}