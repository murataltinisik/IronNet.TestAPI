using IronNet.Core.Querying;
using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;

namespace TestAPI.Business.Features.Backups.Queries.GetPaginate;

[SkipRateLimit]
[RequirePermission("Backups.List")]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[Cacheable("Backups-page-{Page}-size-{Size}", 30)]
public class GetPaginateBackupQuery : IPaginatedRequest, IRequest<PaginateResponse<GetPaginateBackupQueryItemDto>>, IFilterableRequest
{
    // Client filter, e.g. "createdAt ge '2026-01-01'"; the allowed names are in the feature's QueryFields.
    public string? Filter { get; set; }

    // Comma-separated sort fields, "-" for descending, e.g. "-createdAt"; empty keeps the newest first.
    public string? Sort { get; set; }
}
