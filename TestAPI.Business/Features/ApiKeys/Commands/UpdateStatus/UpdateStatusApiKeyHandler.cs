using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.ApiKeys.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.ApiKeys.Commands.UpdateStatus;

public class UpdateStatusApiKeyHandler : IRequestHandler<UpdateStatusApiKeyCommand, UpdateStatusApiKeyResponse>
{
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly ApiKeyBusinessRules _apiKeyBusinessRules;
    private readonly IMapper _mapper;

    public UpdateStatusApiKeyHandler(
        IApiKeyRepository apiKeyRepository,
        ApiKeyBusinessRules apiKeyBusinessRules,
        IMapper mapper)
    {
        _apiKeyRepository = apiKeyRepository;
        _apiKeyBusinessRules = apiKeyBusinessRules;
        _mapper = mapper;
    }

    public async Task<UpdateStatusApiKeyResponse> Handle(UpdateStatusApiKeyCommand request, CancellationToken cancellationToken)
    {
        // Ensure the API key record exists.
        ApiKey apiKey = await _apiKeyBusinessRules.MustBeByIdAsync(request.Id, cancellationToken);

        // Set previous state for auditable
        request.PreviousState = new { apiKey.IsActive };
        
        // Apply the new status to the API key.
        apiKey.IsActive = request.IsActive;
        await _apiKeyRepository.UpdateAsync(apiKey, cancellationToken);
        
        // Set Current State for auditable
        request.CurrentState = new { apiKey.IsActive };

        // Return the mapped response DTO.
        return _mapper.Map<UpdateStatusApiKeyResponse>(apiKey);
    }
}