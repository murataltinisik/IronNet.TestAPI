using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using IronNet.Jwt;
using Microsoft.Extensions.Options;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Services.Implementations;

public class UserSessionCacheService : IUserSessionCacheService
{
    private readonly JwtOptions _options;
    private readonly ICacheService _cacheService;

    public UserSessionCacheService(ICacheService cacheService, IOptions<JwtOptions> options)
    {
        _options = options.Value;
        _cacheService = cacheService;
    }

    public Task SetAsync(User user, string familyId, Guid loginHistoryId, CancellationToken cancellationToken) =>
        _cacheService.SetAsync(
            IronNet.Core.Caching.CacheKeys.User(user.Id),
            new UserStatusCacheEntry
            {
                UserId = user.Id,
                FamilyId = familyId,
                LoginHistoryId = loginHistoryId,
                IsActive = user.IsActive,
                IsLocked = user.IsLocked
            },
            // Expiration is defined in one place: the refresh token lifetime.
            expiration: TimeSpan.FromDays(_options.RefreshTokenExpirationInDays),
            cancellationToken);
}