using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.ApiKeys.Exceptions;
using TestAPI.Business.Features.ApiKeys.Rules;
using TestAPI.Business.Features.VerificationCodes.Exceptions;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.ApiKeys.Commands.Regenerate;

public class RegenerateApiKeyHandler : IRequestHandler<RegenerateApiKeyCommand, RegenerateApiKeyResponse>
{
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IHashService _hashService;
    private readonly IRandomStringService _randomStringService;
    private readonly ApiKeyBusinessRules _apiKeyBusinessRules;
    private readonly ILocalizationService _localizationService;

    public RegenerateApiKeyHandler(
        IApiKeyRepository apiKeyRepository,
        IVerificationCodeService verificationCodeService,
        ICurrentUserService currentUserService,
        IHashService hashService,
        IRandomStringService randomStringService,
        ApiKeyBusinessRules apiKeyBusinessRules,
        ILocalizationService localizationService)
    {
        _apiKeyRepository = apiKeyRepository;
        _verificationCodeService = verificationCodeService;
        _currentUserService = currentUserService;
        _hashService = hashService;
        _randomStringService = randomStringService;
        _apiKeyBusinessRules = apiKeyBusinessRules;
        _localizationService = localizationService;
    }

    public async Task<RegenerateApiKeyResponse> Handle(RegenerateApiKeyCommand request, CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from the current session.
        Guid.TryParse(_currentUserService.UserId, out var userId);

        // Validate the verification code sent to the user's email.
        bool isValid = await _verificationCodeService.ValidateAsync(userId, request.Code, VerificationCodeType.ApiKeyAccess, cancellationToken);
        if (!isValid)
            throw new InvalidVerificationCodeException(_localizationService.Translate("Exceptions.Auth.InvalidVerificationCode"));

        // Consume the verification code so it cannot be reused.
        await _verificationCodeService.ConsumeAsync(userId, request.Code, VerificationCodeType.ApiKeyAccess, cancellationToken);

        // Ensure the API key record exists.
        ApiKey apiKey = await _apiKeyBusinessRules.MustBeByIdAsync(request.Id, cancellationToken);

        // Generate a new prefix and secret for the API key.
        string prefix = _randomStringService.GenerateAlphanumeric(8);
        string secret = _randomStringService.GenerateUrlSafe(32);
        string plainTextKey = $"{prefix}.{secret}";

        // Update the API key record with the new prefix and hashed secret.
        apiKey.Prefix = prefix;
        apiKey.SecretHash = _hashService.Hash(secret);
        await _apiKeyRepository.UpdateAsync(apiKey, cancellationToken);

        // Return the plain-text key once — it will never be retrievable again.
        return new RegenerateApiKeyResponse
        {
            Key = plainTextKey,
            Prefix = prefix,
            ExpiresAt = apiKey.ExpiresAt
        };
    }
}