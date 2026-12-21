using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Queries.GetLookup;

public class GetLookupPermissionHandler : IRequestHandler<GetLookupPermissionQuery, IEnumerable<GetLookupPermissionQueryItemDto>>
{
    private readonly IPermissionRepository _PermissionRepository;
    private readonly IMapper _mapper;

    public GetLookupPermissionHandler(IPermissionRepository PermissionRepository, IMapper mapper)
    {
        _PermissionRepository = PermissionRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GetLookupPermissionQueryItemDto>> Handle(GetLookupPermissionQuery request, CancellationToken cancellationToken)
    {
        // Fetch all Permission records ordered by key ascending.
        IEnumerable<Permission> Permissions = await _PermissionRepository.GetAllAsync(
            orderBy: x => x.OrderByDescending(x => x.CreatedAt),
            cancellationToken: cancellationToken
        );

        // Map the result to the lightweight lookup DTO.
        return _mapper.Map<IEnumerable<GetLookupPermissionQueryItemDto>>(Permissions);
    }
}