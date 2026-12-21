using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;

namespace TestAPI.Business.Features.UserSessions.Queries.GetPaginate;

[RequirePermission("Sessions.List")]
[RequireRole("SUPER_ADMIN", "USER_MANAGER")]
public class GetPaginateSessionQuery : IPaginatedRequest, IRequest<IEnumerable<GetPaginateSessionQueryItemDto>>;