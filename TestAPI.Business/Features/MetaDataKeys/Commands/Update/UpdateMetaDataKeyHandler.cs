using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.MetaDataKeys.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Update;

public class UpdateMetaDataKeyHandler : IRequestHandler<UpdateMetaDataKeyCommand, UpdateMetaDataKeyResponse>
{
    private readonly IMapper _mapper;
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;
    private readonly MetaDataKeyBusinessRules _metaDataKeyBusinessRules;

    public UpdateMetaDataKeyHandler(
        IMapper mapper,
        IMetaDataKeyRepository metaDataKeyRepository,
        MetaDataKeyBusinessRules metaDataKeyBusinessRules)
    {
        _mapper = mapper;
        _metaDataKeyRepository = metaDataKeyRepository;
        _metaDataKeyBusinessRules = metaDataKeyBusinessRules;
    }

    public async Task<UpdateMetaDataKeyResponse> Handle(UpdateMetaDataKeyCommand request, CancellationToken cancellationToken)
    {
        // Ensure the metadata key exists before attempting the update.
        MetaDataKey metaDataKey = await _metaDataKeyBusinessRules.MustExistByIdAsync(request.Id, cancellationToken);

        // Ensure no other metadata key already uses the new key string.
        await _metaDataKeyBusinessRules.CannotBeDuplicateKeyAsync(request.Key, excludeId: request.Id, cancellationToken: cancellationToken);

        // Apply the updated values.
        metaDataKey.Key = request.Key;
        metaDataKey.Description = request.Description;
        await _metaDataKeyRepository.UpdateAsync(metaDataKey, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<UpdateMetaDataKeyResponse>(metaDataKey);
    }
}