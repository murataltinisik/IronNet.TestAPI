using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.ApiKeys.Commands.Regenerate;
using TestAPI.Business.Features.ApiKeys.Commands.UpdateStatus;
using TestAPI.Business.Features.ApiKeys.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.ApiKeys.Mappings;

public class ApiKeyProfile : Profile
{
    public ApiKeyProfile()
    {
        // ApiKey entity → GetPaginateApiKeyQueryItemDto
        CreateMap<ApiKey, GetPaginateApiKeyQueryItemDto>();
        CreateMap<Paginate<ApiKey, Guid>, PaginateResponse<GetPaginateApiKeyQueryItemDto>>();

        // ApiKey entity → UpdateStatusApiKeyResponse
        CreateMap<ApiKey, UpdateStatusApiKeyResponse>();
    }
}