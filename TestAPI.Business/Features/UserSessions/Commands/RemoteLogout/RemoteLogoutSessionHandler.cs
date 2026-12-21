using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.Features.LoginHistories.Exceptions;
using TestAPI.Business.Features.LoginHistories.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserSessions.Commands.RemoteLogout;

public class RemoteLogoutSessionHandler : IRequestHandler<RemoteLogoutSessionCommand, RemoteLogoutSessionResponse>
{
    private readonly IJwtService _jwtService;
    private readonly ICacheService _cacheService;
    private readonly ILocalizationService _localizationService;
    private readonly LoginHistoryBusinessRules _loginHistoryBusinessRules;

    public RemoteLogoutSessionHandler(IJwtService jwtService, ICacheService cacheService, ILocalizationService localizationService, LoginHistoryBusinessRules loginHistoryBusinessRules)
    {
        _jwtService = jwtService;
        _cacheService = cacheService;
        _localizationService = localizationService;
        _loginHistoryBusinessRules = loginHistoryBusinessRules;
    }

    public async Task<RemoteLogoutSessionResponse> Handle(RemoteLogoutSessionCommand request, CancellationToken cancellationToken)
    {
        // Resolve the session from its login history entry; throws if not found.
        LoginHistory loginHistory = await _loginHistoryBusinessRules.MustBeByIdAsync(request.HistoryId, cancellationToken: cancellationToken);

        // Failed attempts for unknown users have no user id, so there is no session to end.
        if (loginHistory.UserId is null)
            throw new LoginHistoryNotFoundException(_localizationService.Translate("Exceptions.LoginHistory.NotFound"));

        // Cache key of the user's session entry.
        string cacheKey = IronNet.Core.Caching.CacheKeys.User(loginHistory.UserId.Value);

        // The session entry holds the refresh token family of the current login.
        var status = await _cacheService.GetAsync<UserStatusCacheEntry>(cacheKey, cancellationToken);

        // Revoke that family so it cannot be refreshed even after the user signs in again.
        if (!string.IsNullOrWhiteSpace(status?.FamilyId))
            await _jwtService.RevokeFamilyAsync(status.FamilyId, cancellationToken);

        // Evict the session entry so the next request fails with SessionTerminated.
        await _cacheService.RemoveAsync(cacheKey, cancellationToken);

        // Localized success message.
        return new RemoteLogoutSessionResponse
        {
            Message = _localizationService.Translate("Responses.UserSessions.RemoteLogout.Success")
        };
    }
}