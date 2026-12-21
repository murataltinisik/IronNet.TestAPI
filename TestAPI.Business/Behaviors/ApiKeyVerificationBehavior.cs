using IronNet.Core.Attributes;
using IronNet.Core.Exceptions;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.ApiKeys.Rules;

namespace TestAPI.Business.Behaviors;

/// <summary>
/// Verifies a server-to-server API key (sent via the X-Api-Key header,
/// formatted as "prefix.secret") for requests marked with [AllowApiKey].
/// Requests not marked [AllowApiKey] never accept an API key — they
/// proceed to AuthorizationBehavior's normal JWT/role checks instead.
/// <remarks>
/// Only <c>where TRequest : notnull</c>: MediatR silently skips a behavior whose constraints a request
/// does not fit, so <c>where TResponse : class</c> would leave out every command returning bool, int,
/// Guid or nothing (analyzer IRN006).
/// </remarks>
public class ApiKeyVerificationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const string ApiKeyHeaderName = "X-Api-Key";

    private readonly ApiKeyBusinessRules _apiKeyBusinessRules;
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly IHashService _hashService;
    private readonly IHttpHeaderService _httpHeaderService;
    private readonly ILocalizationService _localizationService;
    private readonly IApiKeyContext _apiKeyContext;

    public ApiKeyVerificationBehavior(
        ApiKeyBusinessRules apiKeyBusinessRules,
        IApiKeyRepository apiKeyRepository,
        IHashService hashService,
        IHttpHeaderService httpHeaderService,
        ILocalizationService localizationService,
        IApiKeyContext apiKeyContext)
    {
        _apiKeyBusinessRules = apiKeyBusinessRules;
        _apiKeyRepository = apiKeyRepository;
        _hashService = hashService;
        _httpHeaderService = httpHeaderService;
        _localizationService = localizationService;
        _apiKeyContext = apiKeyContext;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        bool allowsApiKey = typeof(TRequest)
            .GetCustomAttributes(typeof(AllowApiKeyAttribute), inherit: true)
            .Any();

        // This command doesn't accept API key auth at all — proceed
        // through the normal JWT pipeline (AuthorizationBehavior, etc.)
        if (!allowsApiKey)
        {
            return await next(cancellationToken);
        }

        string? providedKey = _httpHeaderService.GetHeader(ApiKeyHeaderName);

        if (string.IsNullOrWhiteSpace(providedKey) || !providedKey.Contains('.'))
        {
            throw new UnauthenticatedException(_localizationService.Translate("Exceptions.ApiKey.Missing"));
        }

        string[] parts = providedKey.Split('.', 2);
        string prefix = parts[0];
        string secret = parts[1];

        // Looks up the record by its prefix, and confirms it's active
        // and not expired — throws ApiKeyInvalidException otherwise.
        var apiKey = await _apiKeyBusinessRules.MustBeValidByPrefixAsync(prefix, cancellationToken);

        if (!_hashService.Verify(secret, apiKey.SecretHash))
            throw new UnauthenticatedException(_localizationService.Translate("Exceptions.ApiKey.Invalid"));

        // Recorded for auditing/identifying stale keys — not critical to
        // the request's success, so failures here shouldn't block it.
        apiKey.LastUsedAt = DateTime.UtcNow;
        await _apiKeyRepository.UpdateAsync(apiKey, cancellationToken);

        // AuthorizationBehavior lets an [AllowApiKey] request skip the user checks only when the key was
        // verified here; without this mark the request needs a signed-in user like any other.
        _apiKeyContext.MarkAuthenticated(prefix);
        
        return await next(cancellationToken);
    }
}