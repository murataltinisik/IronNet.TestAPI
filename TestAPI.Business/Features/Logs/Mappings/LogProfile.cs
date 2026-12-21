using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.Logs.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Logs.Mappings;

public class LogProfile : Profile
{
    public LogProfile()
    {
        CreateMap<Log, GetPaginateLogQueryItemDto>();
        CreateMap<Paginate<Log, int>, PaginateResponse<GetPaginateLogQueryItemDto>>();
    }
}