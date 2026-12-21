using IronNet.Core.Querying;
using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.Features.UserSettings.Queries.GetPaginate;

namespace TestAPI.Business.Features.UserSettings.Queries.GetPaginateByUser;

public class GetPaginateUserSettingByUserQuery : IPaginatedRequest, IRequest<PaginateResponse<GetPaginateUserSettingByUserQueryItemDto>>, IFilterableRequest
{
    // Client filter, e.g. "createdAt ge '2026-01-01'"; the allowed names are in the feature's QueryFields.
    public string? Filter { get; set; }

    // Comma-separated sort fields, "-" for descending, e.g. "-createdAt"; empty keeps the newest first.
    public string? Sort { get; set; }
}
