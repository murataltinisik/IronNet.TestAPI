using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.Roles.Queries.GetLookup;

[SkipRateLimit]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Roles.List")]
[Cacheable("Roles-lookup", 30)]
public class GetLookupRoleQuery : IRequest<IEnumerable<GetLookupRoleQueryItemDto>>;
