using IronNet.Core.Querying;
using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;

namespace TestAPI.Business.Features.AuditLogs.Queries.GetPaginate;

[SkipRateLimit]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("AuditLogs.List")]
// Not cached: the framework appends these rows outside any command, so no [CacheRemove]
// could keep a cached page fresh.
public class GetPaginateAuditLogQuery : IPaginatedRequest, IRequest<PaginateResponse<GetPaginateAuditLogQueryItemDto>>, IFilterableRequest
{
    // Client filter, e.g. "createdAt ge '2026-01-01'"; the allowed names are in the feature's QueryFields.
    public string? Filter { get; set; }

    // Comma-separated sort fields, "-" for descending, e.g. "-createdAt"; empty keeps the newest first.
    public string? Sort { get; set; }
}
