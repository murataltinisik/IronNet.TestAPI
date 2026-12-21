using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using IronNet.Jwt;
using MediatR;
using Microsoft.Extensions.Options;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Auth.Commands.TwoFactorVerify;

public class TwoFactorVerifyHandler : IRequestHandler<TwoFactorVerifyCommand, TwoFactorVerifyResponse>
{
    private readonly IJwtService _jwtService;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ILoginHistoryService _loginHistoryService;
    private readonly IClaimsBuilderService _claimsBuilderService;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly IUserSessionCacheService _userSessionCacheService;

    public TwoFactorVerifyHandler(
        IJwtService jwtService,
        UserBusinessRules userBusinessRules,
        ILoginHistoryService loginHistoryService,
        IClaimsBuilderService claimsBuilderService,
        IVerificationCodeService verificationCodeService,
        IUserSessionCacheService userSessionCacheService
    )
    {
        _jwtService = jwtService;
        _userBusinessRules = userBusinessRules;
        _loginHistoryService = loginHistoryService;
        _claimsBuilderService = claimsBuilderService;
        _verificationCodeService = verificationCodeService;
        _userSessionCacheService = userSessionCacheService;
    }

    public async Task<TwoFactorVerifyResponse> Handle(TwoFactorVerifyCommand request, CancellationToken cancellationToken)
    {
        // Find the user from the first login step; throws if not found.
        var user = await _userBusinessRules.MustBeByIdAsync(request.UserId, cancellationToken: cancellationToken);

        // Throws if the account was deactivated after the first step.
        _userBusinessRules.MustBeActive(user);
        // Throws if the account was locked after the first step.
        _userBusinessRules.MustNotBeLocked(user);

        try
        {
            // Validate and consume the 2FA code; throws if invalid or expired.
            await _verificationCodeService.ValidateAndConsumeAsync(user.Id, request.Code, VerificationCodeType.TwoFactorAuthentication, cancellationToken);
        }
        catch
        {
            // Record the failed attempt, then rethrow the original error.
            _ = _loginHistoryService.SaveAsync(user.Id, user.Email, LoginStatusType.InvalidTwoFactorCode);
            throw;
        }

        // 2FA passed, so this is a new login with a new refresh token family.
        string familyId = Guid.NewGuid().ToString();

        // Build the access token claims, including "fid" so logout can revoke this family.
        var claims = await _claimsBuilderService.BuildAsync(user, familyId, cancellationToken);

        // Sign the access token with the claims.
        string accessToken = _jwtService.GenerateToken(claims);
        // Generate a random refresh token value.
        string refreshToken = _jwtService.GenerateRefreshToken();

        // Store the refresh token in Redis under the same family as the "fid" claim.
        await _jwtService.StoreRefreshTokenAsync(refreshToken, user.Id.ToString(), familyId, cancellationToken);

        // Record the successful login; its id is linked to the session below.
        LoginHistory loginHistory = await _loginHistoryService.SaveAsync(user.Id, user.Email, LoginStatusType.Success);

        // Cache the session/status for the refresh token lifetime; refresh extends it on rotation.
        await _userSessionCacheService.SetAsync(user, familyId, loginHistory.Id, cancellationToken);

        // Return the token pair.
        return new TwoFactorVerifyResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}