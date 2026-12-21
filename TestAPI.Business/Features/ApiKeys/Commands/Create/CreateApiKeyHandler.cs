using System.Security.Cryptography;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.ApiKeys.Commands.Create;

public class CreateApiKeyHandler : IRequestHandler<CreateApiKeyCommand, CreateApiKeyResponse>
{
    private readonly IHashService _hashService;
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly ICurrentUserService _currentUserService;

    public CreateApiKeyHandler(IApiKeyRepository apiKeyRepository, IHashService hashService, ICurrentUserService currentUserService)
    {
        _hashService = hashService;
        _apiKeyRepository = apiKeyRepository;
        _currentUserService = currentUserService;
    }

    public async Task<CreateApiKeyResponse> Handle(CreateApiKeyCommand request, CancellationToken cancellationToken)
    {
        // The prefix is short, non-secret, and used purely to look up
        // the right record quickly (see ApiKeyVerificationBehavior).
        string prefix = GenerateRandomString(8);

        // The secret is the actual credential — only its hash is ever
        // stored, so this exact value can never be recovered later.
        string secret = GenerateRandomString(32);

        var apiKey = new ApiKey
        {
            Prefix = prefix,
            SecretHash = _hashService.Hash(secret),
            Name = request.Name,
            ExpiresAt = request.ExpiresAt,
            CreatedById = Guid.Parse(_currentUserService.UserId!),
            IsActive = true
        };

        await _apiKeyRepository.AddAsync(apiKey, cancellationToken);

        return new CreateApiKeyResponse
        {
            Id = apiKey.Id,
            Name = apiKey.Name,
            ApiKey = $"{prefix}.{secret}"
        };
    }

    /// <summary>
    /// Generates a cryptographically random, URL-safe string of the
    /// given length using Base64 (minus padding/non-alphanumeric chars).
    /// </summary>
    private static string GenerateRandomString(int length)
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(length);
        return Convert.ToBase64String(bytes)
            .Replace("+", string.Empty)
            .Replace("/", string.Empty)
            .Replace("=", string.Empty)[..length];
    }
}