using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using IronNet.Jwt;
using MediatR;
using Microsoft.Extensions.Options;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Business.Features.UserSessions.Exceptions;

namespace TestAPI.Business.Features.Auth.Commands.RefreshToken;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IJwtService _jwtService;
    private readonly ICacheService _cacheService;
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ILocalizationService _localizationService;
    private readonly IClaimsBuilderService _claimsBuilderService;
    private readonly IUserSessionCacheService _userSessionCacheService;

    public RefreshTokenHandler(
        IJwtService jwtService,
        ICacheService cacheService,
        IOptions<JwtOptions> options,
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules,
        ILocalizationService localizationService,
        IClaimsBuilderService claimsBuilderService,
        IUserSessionCacheService userSessionCacheService
    )
    {
        _jwtService = jwtService;
        _cacheService = cacheService;
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
        _localizationService = localizationService;
        _claimsBuilderService = claimsBuilderService;
        _userSessionCacheService = userSessionCacheService;
    }

 public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Rotate the refresh token within its family; returns the owner, the family and the new token.
        var (userIdValue, familyId, newRefreshToken) = await _jwtService.RotateRefreshTokenAsync(request.RefreshToken, cancellationToken);
        // The user id stored with the refresh token.
        var userId = Guid.Parse(userIdValue);

        // Cache key of the user's session/status entry.
        string statusKey = IronNet.Core.Caching.CacheKeys.User(userId);

        // A missing entry means the session was ended by logout or has expired.
        var status = await _cacheService.GetAsync<UserStatusCacheEntry>(statusKey, cancellationToken);
        if (status is null)
            throw new SessionTerminatedException(_localizationService.Translate("Exceptions.UserSessions.SessionTerminated"));

        // Load the current user state; they may have been deactivated or locked since login.
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken: cancellationToken);
        if (user is null)
            throw new SessionTerminatedException(_localizationService.Translate("Exceptions.UserSessions.SessionTerminated"));

        // Throws if the account has been deactivated.
        _userBusinessRules.MustBeActive(user);
        // Throws if the account has been locked.
        _userBusinessRules.MustNotBeLocked(user);

        // Rebuild the claims with the same family id; a refresh never starts a new family.
        var claims = await _claimsBuilderService.BuildAsync(user, familyId, cancellationToken);
       
        // Sign the new access token.
        string newAccessToken = _jwtService.GenerateToken(claims);

        // Refresh the status entry with current values and extend its lifetime.
        await _userSessionCacheService.SetAsync(user, familyId, status.LoginHistoryId, cancellationToken);

        // Return the new token pair.
        return new RefreshTokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}