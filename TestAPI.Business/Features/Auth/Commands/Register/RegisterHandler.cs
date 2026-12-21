using IronNet.Core.Caching;
using IronNet.Core.Interfaces;
using IronNet.Jwt;
using MediatR;
using Microsoft.Extensions.Options;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Auth.Commands.Register;

public class RegisterHandler : IRequestHandler<RegisterCommand, RegisterResponse>
{
    private readonly IJwtService _jwtService;
    private readonly IHashService _hashService;
    private readonly ICacheService _cacheService;
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ILoginHistoryService _loginHistoryService;
    private readonly IClaimsBuilderService _claimsBuilderService;
    private readonly IUserSessionCacheService _userSessionCacheService;

    public RegisterHandler(
        IJwtService jwtService,
        IHashService hashService,
        ICacheService cacheService,
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules,
        ILoginHistoryService loginHistoryService,
        IClaimsBuilderService claimsBuilderService,
        IUserSessionCacheService userSessionCacheService
    )
    {
        _jwtService = jwtService;
        _hashService = hashService;
        _cacheService = cacheService;
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
        _loginHistoryService = loginHistoryService;
        _claimsBuilderService = claimsBuilderService;
        _userSessionCacheService = userSessionCacheService;
    }

    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Throws if the email is already registered.
        await _userBusinessRules.CannotBeDuplicateEmailAsync(request.Email, cancellationToken: cancellationToken);
        // Throws if the username is already taken.
        await _userBusinessRules.CannotBeDuplicateUsernameAsync(request.Username, cancellationToken: cancellationToken);

        // Create the new user; flags are set explicitly so the starting state is visible here.
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Surname = request.Surname,
            Username = request.Username,
            Email = request.Email,
            Password = _hashService.Hash(request.Password),
            IsActive = true,
            IsEmailConfirmed = false,
            IsLocked = false,
            IsTwoFactorEnabled = false
        };

        // Add the user to the DbContext; TransactionBehavior commits it.
        await _userRepository.AddAsync(user, cancellationToken);

        // Record registration as the first login, in the same DbContext so both commit atomically.
        LoginHistory loginHistory = await _loginHistoryService.AddAsync(user.Id, request.Email, LoginStatusType.Success, cancellationToken);

        // Registration starts a new session, so it gets a new refresh token family.
        string familyId = Guid.NewGuid().ToString();

        // Build the claims (identity only for a new account), including "fid" for logout.
        var claims = await _claimsBuilderService.BuildAsync(user, familyId, cancellationToken);

        // Sign the access token with the claims.
        string accessToken = _jwtService.GenerateToken(claims);
        // Generate a random refresh token value.
        string refreshToken = _jwtService.GenerateRefreshToken();

        // Store the refresh token in Redis under the same family as the "fid" claim.
        await _jwtService.StoreRefreshTokenAsync(refreshToken, user.Id.ToString(), familyId, cancellationToken);

        // Cache the session/status for the refresh token lifetime; refresh extends it on rotation.
        await _userSessionCacheService.SetAsync(user, familyId, loginHistory.Id, cancellationToken);

        // The user lists are cached (GetPaginateUserQuery, GetLookupUserQuery). [CacheRemove] allows one
        // key per command and this one already clears LoginHistories, so the Users prefix goes here.
        await _cacheService.RemoveByPrefixAsync("Users", cancellationToken);

        // Return the new user's info and token pair.
        return new RegisterResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}