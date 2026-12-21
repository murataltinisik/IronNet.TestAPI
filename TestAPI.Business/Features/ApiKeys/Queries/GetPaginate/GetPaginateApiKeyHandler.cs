using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.ApiKeys.Queries;

namespace TestAPI.Business.Features.ApiKeys.Queries.GetPaginate;

public class GetPaginateApiKeyHandler : IRequestHandler<GetPaginateApiKeyQuery, PaginateResponse<GetPaginateApiKeyQueryItemDto>>
{
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly IMapper _mapper;

    public GetPaginateApiKeyHandler(IApiKeyRepository apiKeyRepository, IMapper mapper)
    {
        _apiKeyRepository = apiKeyRepository;
        _mapper = mapper;
    }

    public async Task<PaginateResponse<GetPaginateApiKeyQueryItemDto>> Handle(GetPaginateApiKeyQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated API key records from the repository.
        Paginate<ApiKey, Guid> apiKeys = await _apiKeyRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: ApiKeyQueryFields.Fields.Filter(request.Filter),
            orderBy: ApiKeyQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateApiKeyQueryItemDto>>(apiKeys);
    }
}