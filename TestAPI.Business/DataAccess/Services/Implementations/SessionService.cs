using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using IronNet.Jwt;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Entity;
using CacheKeys = IronNet.Core.Caching.CacheKeys;

namespace TestAPI.Business.DataAccess.Services.Implementations;

public class SessionService : ISessionService
{
    // "ironnet:user-status:" — derived from CacheKeys so the scan pattern can never drift from the write format.
    private static readonly string UserKeyPrefix =
        IronNet.Core.Caching.CacheKeys.User(Guid.Empty)[..^Guid.Empty.ToString().Length];

    private readonly IConnectionMultiplexer _redis;
    private readonly ICacheService _cacheService;
    private readonly TimeSpan _sessionLifetime;

    public SessionService(IConnectionMultiplexer redis, ICacheService cacheService, IOptions<JwtOptions> options)
    {
        _redis = redis;
        _cacheService = cacheService;
        _sessionLifetime = TimeSpan.FromDays(options.Value.RefreshTokenExpirationInDays);
    }

    public Task StartAsync(User user, Guid loginHistoryId, CancellationToken cancellationToken = default)
        => _cacheService.SetAsync(
            IronNet.Core.Caching.CacheKeys.User(user.Id),
            new UserStatusCacheEntry
            {
                UserId = user.Id,
                LoginHistoryId = loginHistoryId,
                IsActive = user.IsActive,
                IsLocked = user.IsLocked
            },
            expiration: _sessionLifetime,
            cancellationToken);

    public Task<UserStatusCacheEntry?> GetAsync(Guid userId, CancellationToken cancellationToken = default)
        => _cacheService.GetAsync<UserStatusCacheEntry>(IronNet.Core.Caching.CacheKeys.User(userId), cancellationToken);

    public Task RefreshAsync(User user, Guid loginHistoryId, CancellationToken cancellationToken = default)
        => StartAsync(user, loginHistoryId, cancellationToken);

    public Task EndAsync(Guid userId, CancellationToken cancellationToken = default)
        => _cacheService.RemoveAsync(IronNet.Core.Caching.CacheKeys.User(userId), cancellationToken);

    // Every status key (CacheKeys.User) is an active session.
    public async Task<(IReadOnlyList<Guid> UserIds, long TotalCount)> GetActiveUserIdsAsync(int page, int size, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (size < 1) size = 1;

        var userIds = new HashSet<Guid>();

        foreach (var endpoint in _redis.GetEndPoints())
        {
            var server = _redis.GetServer(endpoint);
            if (!server.IsConnected || server.IsReplica) continue;

            // KeysAsync uses SCAN under the hood (non-blocking), not KEYS *.
            await foreach (var key in server.KeysAsync(pattern: $"{UserKeyPrefix}*", pageSize: 500).WithCancellation(cancellationToken))
            {
                var suffix = key.ToString()[UserKeyPrefix.Length..];

                // Only {prefix}{guid} — skip anything like {prefix}{guid}:something.
                if (Guid.TryParse(suffix, out var userId))
                    userIds.Add(userId);
            }
        }

        // SCAN order is not stable, so sort to keep pagination consistent.
        var ordered = userIds.OrderBy(id => id).ToList();
        var pageItems = ordered.Skip((page - 1) * size).Take(size).ToList();

        return (pageItems, ordered.Count);
    }
}