using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using MediatR;

namespace TestAPI.Business.Features.Users.Queries.GetLookup;

[SkipRateLimit]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("Users.List")]
[Cacheable("Users-lookup", 30)]
public class GetLookupUserQuery : IRequest<IEnumerable<GetLookupUserQueryItemDto>>;
