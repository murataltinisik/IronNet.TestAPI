using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.MetaDataKeys.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Commands.Delete;

public class DeleteMetaDataKeyHandler : IRequestHandler<DeleteMetaDataKeyCommand, DeleteMetaDataKeyResponse>
{
    private readonly IMapper _mapper;
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;
    private readonly MetaDataKeyBusinessRules _metaDataKeyBusinessRules;

    public DeleteMetaDataKeyHandler(
        IMapper mapper,
        IMetaDataKeyRepository metaDataKeyRepository,
        MetaDataKeyBusinessRules metaDataKeyBusinessRules)
    {
        _mapper = mapper;
        _metaDataKeyRepository = metaDataKeyRepository;
        _metaDataKeyBusinessRules = metaDataKeyBusinessRules;
    }

    public async Task<DeleteMetaDataKeyResponse> Handle(DeleteMetaDataKeyCommand request, CancellationToken cancellationToken)
    {
        // Ensure the metadata key exists before attempting deletion.
        MetaDataKey metaDataKey = await _metaDataKeyBusinessRules.MustExistByIdAsync(request.Id, cancellationToken);

        // Soft-delete the metadata key.
        await _metaDataKeyRepository.DeleteAsync(metaDataKey, cancellationToken: cancellationToken);

        // Return the deleted metadata key's id.
        return _mapper.Map<DeleteMetaDataKeyResponse>(metaDataKey);
    }
}