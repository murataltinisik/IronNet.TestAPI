using IronNet.Core.Querying;
using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.LoginHistories.Queries.GetPaginate;

[SkipRateLimit]
// Signed-in users only (the handler reads the caller's id), and the key names whose history and
// which status it holds: the old "LoginHistories-page-{Page}-size-{Size}" served one user's
// history to the next caller for 30 minutes.
[Cacheable("LoginHistories-page-{Page}-size-{Size}-user-{UserId}-status-{Status}", 30, PerUser = true)]
public class GetPaginateLoginHistoryQuery : IPaginatedRequest, IRequest<PaginateResponse<GetPaginateLoginHistoryQueryItemDto>>, IFilterableRequest
{
    // Filter by a specific user, optional.
    public Guid? UserId { get; set; }

    // Filter by login status, optional.
    public LoginStatusType? Status { get; set; } = LoginStatusType.Success;

    // Client filter, e.g. "createdAt ge '2026-01-01'"; the allowed names are in the feature's QueryFields.
    public string? Filter { get; set; }

    // Comma-separated sort fields, "-" for descending, e.g. "-createdAt"; empty keeps the newest first.
    public string? Sort { get; set; }
}
