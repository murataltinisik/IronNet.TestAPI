using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.ApiKeys.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.ApiKeys.Rules;

/// <summary>
/// Encapsulates the business rules governing ApiKey entities —
/// existence, expiration, and active status checks — keeping handlers
/// and behaviors focused on orchestration rather than validation logic.
/// </summary>
[BusinessRule]
public class ApiKeyBusinessRules
{
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly ILocalizationService _localizationService;

    public ApiKeyBusinessRules(IApiKeyRepository apiKeyRepository, ILocalizationService localizationService)
    {
        _apiKeyRepository = apiKeyRepository;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Ensures an API key with the given id exists, returning it if so.
    /// </summary>
    /// <exception cref="ApiKeyNotFoundException">Thrown when no matching key is found.</exception>
    public async Task<ApiKey> MustBeByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        ApiKey? apiKey = await _apiKeyRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
        if (apiKey is null)
            throw new ApiKeyNotFoundException(_localizationService.Translate("Exceptions.ApiKey.NotFound"));

        return apiKey;
    }

    /// <summary>
    /// Finds an active, non-expired API key by its prefix. Used during
    /// verification, before the secret itself is checked.
    /// </summary>
    /// <exception cref="ApiKeyInvalidException">
    /// Thrown when no matching active, non-expired key is found for the
    /// given prefix.
    /// </exception>
    public async Task<ApiKey> MustBeValidByPrefixAsync(string prefix, CancellationToken cancellationToken)
    {
        ApiKey? apiKey = await _apiKeyRepository.GetSingleAsync(
            predicate: k => k.Prefix == prefix,
            cancellationToken: cancellationToken);

        if (apiKey is null)
            throw new ApiKeyInvalidException(_localizationService.Translate("Exceptions.ApiKey.Invalid"));

        MustBeActive(apiKey);
        MustNotBeExpired(apiKey);

        return apiKey;
    }

    /// <summary>
    /// Ensures the given API key is active (not revoked).
    /// </summary>
    public void MustBeActive(ApiKey apiKey)
    {
        if (!apiKey.IsActive)
            throw new ApiKeyInvalidException(_localizationService.Translate("Exceptions.ApiKey.Revoked"));
    }

    /// <summary>
    /// Ensures the given API key has not expired. Keys with no
    /// ExpiresAt set never expire.
    /// </summary>
    public void MustNotBeExpired(ApiKey apiKey)
    {
        if (apiKey.ExpiresAt.HasValue && apiKey.ExpiresAt.Value <= DateTime.UtcNow)
            throw new ApiKeyInvalidException(_localizationService.Translate("Exceptions.ApiKey.Expired"));
    }
}