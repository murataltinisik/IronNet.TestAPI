using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.MetaDataKeys.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Create;

public class CreateMetaDataKeyHandler : IRequestHandler<CreateMetaDataKeyCommand, CreateMetaDataKeyResponse>
{
    private readonly IMapper _mapper;
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;
    private readonly MetaDataKeyBusinessRules _metaDataKeyBusinessRules;

    public CreateMetaDataKeyHandler(
        IMapper mapper,
        IMetaDataKeyRepository metaDataKeyRepository,
        MetaDataKeyBusinessRules metaDataKeyBusinessRules)
    {
        _mapper = mapper;
        _metaDataKeyRepository = metaDataKeyRepository;
        _metaDataKeyBusinessRules = metaDataKeyBusinessRules;
    }

    public async Task<CreateMetaDataKeyResponse> Handle(CreateMetaDataKeyCommand request, CancellationToken cancellationToken)
    {
        // Ensure no duplicate key exists.
        await _metaDataKeyBusinessRules.CannotBeDuplicateKeyAsync(request.Key, cancellationToken: cancellationToken);

        // Map the command to the entity and persist it.
        MetaDataKey metaDataKey = _mapper.Map<MetaDataKey>(request);
        await _metaDataKeyRepository.AddAsync(metaDataKey, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateMetaDataKeyResponse>(metaDataKey);
    }
}