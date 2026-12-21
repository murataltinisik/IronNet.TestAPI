using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.LoginHistories.Rules;
using TestAPI.Business.Features.Users.Rules;

namespace TestAPI.Business.Features.Auth.Commands.Logout;

public class LogoutHandler : IRequestHandler<LogoutCommand, LogoutResponse>
{
    private readonly IJwtService _jwtService;
    private readonly ISessionService _sessionService;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILocalizationService _localizationService;
    private readonly LoginHistoryBusinessRules _loginHistoryBusinessRules;

    public LogoutHandler(
        IJwtService jwtService,
        ISessionService sessionService,
        UserBusinessRules userBusinessRules,
        ICurrentUserService currentUserService,
        ILocalizationService localizationService,
        LoginHistoryBusinessRules loginHistoryBusinessRules)
    {
        _jwtService = jwtService;
        _sessionService = sessionService;
        _userBusinessRules = userBusinessRules;
        _currentUserService = currentUserService;
        _localizationService = localizationService;
        _loginHistoryBusinessRules = loginHistoryBusinessRules;
    }

    public async Task<LogoutResponse> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // Current user id from the access token; stays Guid.Empty if missing or invalid.
        Guid.TryParse(_currentUserService.UserId, out Guid userId);
        
        // Refresh token family id from the access token's "fid" claim.
        string? familyId = _currentUserService.FamilyId;

        // User must exist; inactive/locked users are not blocked so their session can still be closed.
        await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);

        // The session points to the login history record of this login.
        var session = await _sessionService.GetAsync(userId, cancellationToken);

        // Login history linked to the session must exist.
        if (session is not null)
            await _loginHistoryBusinessRules.MustBeByIdAsync(session.LoginHistoryId, cancellationToken: cancellationToken);

        // Remove the session from cache so the user drops out of active sessions.
        await _sessionService.EndAsync(userId, cancellationToken);

        // Revoke this login's refresh token family; tokens issued before "fid" existed are skipped.
        if (!string.IsNullOrWhiteSpace(familyId))
            await _jwtService.RevokeFamilyAsync(familyId, cancellationToken);

        // Localized success message.
        return new LogoutResponse
        {
            Message = _localizationService.Translate("Responses.Auth.Logout.Success")
        };
    }
}