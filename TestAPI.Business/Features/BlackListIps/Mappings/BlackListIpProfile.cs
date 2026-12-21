using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.BlackListIps.Commands.Create;
using TestAPI.Business.Features.BlackListIps.Commands.Delete;
using TestAPI.Business.Features.BlackListIps.Commands.Restore;
using TestAPI.Business.Features.BlackListIps.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.BlackListIps.Mappings;

public class BlackListIpProfile : Profile
{
    public BlackListIpProfile()
    {
        // CreateBlackListIpCommand → BlacklistedIp entity
        CreateMap<CreateBlackListIpCommand, BlacklistedIp>();

        // BlacklistedIp entity → CreateBlackListIpResponse
        CreateMap<BlacklistedIp, CreateBlackListIpResponse>();

        // BlacklistedIp entity → DeleteBlackListIpResponse
        CreateMap<BlacklistedIp, DeleteBlackListIpResponse>();

        // BlacklistedIp entity → RestoreBlackListIpResponse
        CreateMap<BlacklistedIp, RestoreBlackListIpResponse>();

        // BlacklistedIp entity → GetPaginateBlackListIpQueryItemDto
        CreateMap<BlacklistedIp, GetPaginateBlackListIpQueryItemDto>();
        CreateMap<Paginate<BlacklistedIp, Guid>, PaginateResponse<GetPaginateBlackListIpQueryItemDto>>();
    }
}