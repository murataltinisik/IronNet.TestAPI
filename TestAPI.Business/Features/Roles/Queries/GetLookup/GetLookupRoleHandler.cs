using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Queries.GetLookup;

public class GetLookupRoleHandler : IRequestHandler<GetLookupRoleQuery, IEnumerable<GetLookupRoleQueryItemDto>>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public GetLookupRoleHandler(IRoleRepository roleRepository, IMapper mapper)
    {
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GetLookupRoleQueryItemDto>> Handle(GetLookupRoleQuery request, CancellationToken cancellationToken)
    {
        // Fetch all role records ordered by key ascending.
        IEnumerable<Role> roles = await _roleRepository.GetAllAsync(
            orderBy: x => x.OrderByDescending(x => x.CreatedAt),
            cancellationToken: cancellationToken
        );

        // Map the result to the lightweight lookup DTO.
        return _mapper.Map<IEnumerable<GetLookupRoleQueryItemDto>>(roles);
    }
}