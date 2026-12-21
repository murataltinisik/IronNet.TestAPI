using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Queries.GetLookup;

public class GetLookupMetaDataKeyHandler : IRequestHandler<GetLookupMetaDataKeyQuery, IList<GetLookupMetaDataKeyQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;

    public GetLookupMetaDataKeyHandler(IMapper mapper, IMetaDataKeyRepository metaDataKeyRepository)
    {
        _mapper = mapper;
        _metaDataKeyRepository = metaDataKeyRepository;
    }

    public async Task<IList<GetLookupMetaDataKeyQueryItemDto>> Handle(GetLookupMetaDataKeyQuery request, CancellationToken cancellationToken)
    {
        // Fetch all active metadata keys ordered alphabetically by key.
        IEnumerable<MetaDataKey> metaDataKeys = await _metaDataKeyRepository.GetAllAsync(
            orderBy: x => x.OrderBy(x => x.Key),
            cancellationToken: cancellationToken
        );

        // Map and return the lookup response.
        return _mapper.Map<IList<GetLookupMetaDataKeyQueryItemDto>>(metaDataKeys);
    }
}