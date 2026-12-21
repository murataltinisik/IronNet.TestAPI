using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.Users.Queries;

namespace TestAPI.Business.Features.Users.Queries.GetPaginate;

public class GetPaginateUserHandler : IRequestHandler<GetPaginateUserQuery, PaginateResponse<GetPaginateUserQueryItemDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetPaginateUserHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PaginateResponse<GetPaginateUserQueryItemDto>> Handle(GetPaginateUserQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated user records from the repository.
        Paginate<User, Guid> users = await _userRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: UserQueryFields.Fields.Filter(request.Filter),
            orderBy: UserQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateUserQueryItemDto>>(users);
    }
}