using IronNet.Core.Querying;
using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using IronNet.Core.Pagination;
using MediatR;

namespace TestAPI.Business.Features.BlackListIps.Queries.GetPaginate;

[SkipRateLimit]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("BlackListIps.List")]
[Cacheable("BlackListIps-page-{Page}-size-{Size}", 30)]
public class GetPaginateBlackListIpQuery : IPaginatedRequest, IRequest<PaginateResponse<GetPaginateBlackListIpQueryItemDto>>, IFilterableRequest
{
    // Client filter, e.g. "createdAt ge '2026-01-01'"; the allowed names are in the feature's QueryFields.
    public string? Filter { get; set; }

    // Comma-separated sort fields, "-" for descending, e.g. "-createdAt"; empty keeps the newest first.
    public string? Sort { get; set; }
}
