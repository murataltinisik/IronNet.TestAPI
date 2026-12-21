using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.BlackListIps.Queries;

namespace TestAPI.Business.Features.BlackListIps.Queries.GetPaginate;

public class GetPaginateBlackListIpHandler : IRequestHandler<GetPaginateBlackListIpQuery, PaginateResponse<GetPaginateBlackListIpQueryItemDto>>
{
    private readonly IBlacklistedIpRepository _blacklistedIpRepository;
    private readonly IMapper _mapper;

    public GetPaginateBlackListIpHandler(IBlacklistedIpRepository blacklistedIpRepository, IMapper mapper)
    {
        _blacklistedIpRepository = blacklistedIpRepository;
        _mapper = mapper;
    }

    public async Task<PaginateResponse<GetPaginateBlackListIpQueryItemDto>> Handle(GetPaginateBlackListIpQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated blacklisted IP records from the repository.
        Paginate<BlacklistedIp, Guid> blacklistedIps = await _blacklistedIpRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: BlacklistedIpQueryFields.Fields.Filter(request.Filter),
            orderBy: BlacklistedIpQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateBlackListIpQueryItemDto>>(blacklistedIps);
    }
}