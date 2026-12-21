using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.MetaDataKeys.Queries;

namespace TestAPI.Business.Features.MetaDataKeys.Queries.GetPaginate;

public class GetPaginateMetaDataKeyHandler : IRequestHandler<GetPaginateMetaDataKeyQuery, PaginateResponse<GetPaginateMetaDataKeyQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;

    public GetPaginateMetaDataKeyHandler(IMapper mapper, IMetaDataKeyRepository metaDataKeyRepository)
    {
        _mapper = mapper;
        _metaDataKeyRepository = metaDataKeyRepository;
    }

    public async Task<PaginateResponse<GetPaginateMetaDataKeyQueryItemDto>> Handle(GetPaginateMetaDataKeyQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated metadata keys, optionally filtered by search term.
        Paginate<MetaDataKey, Guid> metaDataKeys = await _metaDataKeyRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: MetaDataKeyQueryFields.Fields.Filter(request.Filter),
            orderBy: MetaDataKeyQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken
        );

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateMetaDataKeyQueryItemDto>>(metaDataKeys);
    }
}