using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.Permissions.Queries;

namespace TestAPI.Business.Features.Permissions.Queries.GetPaginate;

public class GetPaginatePermissionHandler : IRequestHandler<GetPaginatePermissionQuery, PaginateResponse<GetPaginatePermissionQueryItemDto>>
{
    private readonly IPermissionRepository _PermissionRepository;
    private readonly IMapper _mapper;

    public GetPaginatePermissionHandler(IPermissionRepository PermissionRepository, IMapper mapper)
    {
        _PermissionRepository = PermissionRepository;
        _mapper = mapper;
    }

    public async Task<PaginateResponse<GetPaginatePermissionQueryItemDto>> Handle(GetPaginatePermissionQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated Permission records from the repository.
        Paginate<Permission, Guid> Permissions = await _PermissionRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: PermissionQueryFields.Fields.Filter(request.Filter),
            orderBy: PermissionQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginatePermissionQueryItemDto>>(Permissions);
    }
}