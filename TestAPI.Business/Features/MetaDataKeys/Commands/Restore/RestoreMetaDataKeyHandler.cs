using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.MetaDataKeys.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Restore;

public class RestoreMetaDataKeyHandler : IRequestHandler<RestoreMetaDataKeyCommand, RestoreMetaDataKeyResponse>
{
    private readonly IMapper _mapper;
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;
    private readonly MetaDataKeyBusinessRules _metaDataKeyBusinessRules;

    public RestoreMetaDataKeyHandler(
        IMapper mapper,
        IMetaDataKeyRepository metaDataKeyRepository,
        MetaDataKeyBusinessRules metaDataKeyBusinessRules)
    {
        _mapper = mapper;
        _metaDataKeyRepository = metaDataKeyRepository;
        _metaDataKeyBusinessRules = metaDataKeyBusinessRules;
    }

    public async Task<RestoreMetaDataKeyResponse> Handle(RestoreMetaDataKeyCommand request, CancellationToken cancellationToken)
    {
        // Ensure the metadata key is deleted before attempting a restore.
        MetaDataKey metaDataKey = await _metaDataKeyBusinessRules.MustBeDeletedByIdAsync(request.Id, cancellationToken);

        // Restore the soft-deleted metadata key.
        await _metaDataKeyRepository.RestoreAsync(metaDataKey, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<RestoreMetaDataKeyResponse>(metaDataKey);
    }
}