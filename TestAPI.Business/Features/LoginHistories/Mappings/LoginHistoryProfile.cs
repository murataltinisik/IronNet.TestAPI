using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.LoginHistories.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.LoginHistories.Mappings;

public class LoginHistoryProfile : Profile
{
    public LoginHistoryProfile()
    {
        CreateMap<LoginHistory, GetPaginateLoginHistoryQueryItemDto>();
        CreateMap<Paginate<LoginHistory, Guid>, PaginateResponse<GetPaginateLoginHistoryQueryItemDto>>();
    }
}