using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.Permissions.Queries.GetLookup;

[SkipRateLimit]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Permissions.List")]
[Cacheable("Permissions-lookup", 30)]
public class GetLookupPermissionQuery : IRequest<IEnumerable<GetLookupPermissionQueryItemDto>>;
