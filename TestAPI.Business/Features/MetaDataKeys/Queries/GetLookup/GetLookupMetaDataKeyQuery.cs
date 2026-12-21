using IronNet.Core.Attributes;
using IronNet.Core.Pagination;
using MediatR;

namespace TestAPI.Business.Features.MetaDataKeys.Queries.GetLookup;

/// <summary>
/// Returns a flat list of all active metadata keys for use in dropdowns and selection lists.
/// </summary>
[SkipRateLimit]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[Cacheable("MetaDataKeys-lookup", 30)]
public class GetLookupMetaDataKeyQuery : IRequest<IList<GetLookupMetaDataKeyQueryItemDto>>;