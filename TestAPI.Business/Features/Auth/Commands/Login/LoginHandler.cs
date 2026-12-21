using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using IronNet.Core.Mail;
using IronNet.Jwt;
using MediatR;
using Microsoft.Extensions.Options;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Exceptions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IJwtService _jwtService;
    private readonly IHashService _hashService;
    private readonly IMailService _mailService;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ILocalizationService _localizationService;
    private readonly ILoginHistoryService _loginHistoryService;
    private readonly IClaimsBuilderService _claimsBuilderService;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly IUserSessionCacheService _userSessionCacheService;
    

    public LoginHandler(
        IJwtService jwtService,
        IHashService hashService,
        IMailService mailService,
        ICacheService cacheService,
        IOptions<JwtOptions> options,
        UserBusinessRules userBusinessRules,
        ILocalizationService localizationService,
        ILoginHistoryService loginHistoryService,
        IClaimsBuilderService claimsBuilderService,
        IVerificationCodeService verificationCodeService,
        IUserSessionCacheService userSessionCacheService
    )
    {
        _jwtService = jwtService;
        _mailService = mailService;
        _hashService = hashService;
        _userBusinessRules = userBusinessRules;
        _localizationService = localizationService;
        _loginHistoryService = loginHistoryService;
        _claimsBuilderService = claimsBuilderService;
        _verificationCodeService = verificationCodeService;
        _userSessionCacheService = userSessionCacheService;
    }

   public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find the user by email or username; throws if not found.
        var user = await _userBusinessRules.MustBeUserByUniqueValueAsync(request.UniqueValue!, cancellationToken);

        // Check the password against the stored hash.
        bool isPasswordValid = _hashService.Verify(request.Password!, user.Password);
        if (!isPasswordValid)
        {
            // Record the failed attempt.
            _ = _loginHistoryService.SaveAsync(user.Id, request.UniqueValue!, LoginStatusType.InvalidPassword);
            // Same message for wrong email or password, so accounts can't be enumerated.
            throw new InvalidCredentialsException(_localizationService.Translate("Exceptions.Auth.InvalidCredentials"));
        }

        if (!user.IsActive)
        {
            // Record the attempt on an inactive account.
            _ = _loginHistoryService.SaveAsync(user.Id, request.UniqueValue!, LoginStatusType.AccountInactive);
            // Throws because the account is inactive.
            _userBusinessRules.MustBeActive(user);
        }

        if (user.IsLocked)
        {
            // Record the attempt on a locked account.
            _ = _loginHistoryService.SaveAsync(user.Id, request.UniqueValue!, LoginStatusType.AccountLocked);
            // Throws because the account is locked.
            _userBusinessRules.MustNotBeLocked(user);
        }

        if (user.IsTwoFactorEnabled)
        {
            // Generate a 6-digit one-time code for the 2FA step.
            string code = await _verificationCodeService.GenerateAsync(user.Id, 6, VerificationCodeType.TwoFactorAuthentication, cancellationToken);

            // Email the code to the user.
            await _mailService.SendAsync(new SmtpMailMessage
            {
                To = [user.Email],
                Subject = _localizationService.Translate("Mail.Auth.TwoFactor.Subject"),
                Body = _localizationService.Translate("Mail.Auth.TwoFactor.Body", args: code)
            }, cancellationToken);

            // Stop here; tokens are issued only after TwoFactorVerify succeeds.
            return new LoginResponse { RequiresTwoFactor = true, UserId = user.Id };
        }

        // New login means a new refresh token family; this id also goes into the "fid" claim.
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
        LoginHistory loginHistory = await _loginHistoryService.SaveAsync(user.Id, request.UniqueValue!, LoginStatusType.Success);

        // Cache the user's session and status so the auth middleware can skip the database.
        await _userSessionCacheService.SetAsync(user, familyId, loginHistory.Id, cancellationToken);
     
        // Return both tokens; 2FA is never required at this point.
        return new LoginResponse
        {
            UserId = user.Id,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RequiresTwoFactor = false
        };
    }
}