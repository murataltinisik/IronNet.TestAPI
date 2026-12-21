using IronNet.Core.Querying;
using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;

namespace TestAPI.Business.Features.UserMetaDatas.Queries.GetPaginateByUser;

/// <summary>
/// Returns a paginated list of metadata entries belonging to the specified user.
/// </summary>
[Cacheable("UserMetaDatas-by-user-{UserId}-page-{Page}-size-{Size}", 30)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("UserMetaDatas.List")]
public class GetPaginateUserMetaDataByUserQuery : IPaginatedRequest, IRequest<PaginateResponse<GetPaginateUserMetaDataByUserQueryItemDto>>, IFilterableRequest
{
    /// <summary>The id of the user whose metadata entries are being queried.</summary>
    public Guid UserId { get; set; }

    // Client filter, e.g. "createdAt ge '2026-01-01'"; the allowed names are in the feature's QueryFields.
    public string? Filter { get; set; }

    // Comma-separated sort fields, "-" for descending, e.g. "-createdAt"; empty keeps the newest first.
    public string? Sort { get; set; }
}
