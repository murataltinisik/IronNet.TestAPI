using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.Roles.Queries;

namespace TestAPI.Business.Features.Roles.Queries.GetPaginate;

public class GetPaginateRoleHandler : IRequestHandler<GetPaginateRoleQuery, PaginateResponse<GetPaginateRoleQueryItemDto>>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public GetPaginateRoleHandler(IRoleRepository roleRepository, IMapper mapper)
    {
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<PaginateResponse<GetPaginateRoleQueryItemDto>> Handle(GetPaginateRoleQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated role records from the repository.
        Paginate<Role, Guid> roles = await _roleRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: RoleQueryFields.Fields.Filter(request.Filter),
            orderBy: RoleQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateRoleQueryItemDto>>(roles);
    }
}