using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Queries.GetLookup;

public class GetLookupUserHandler : IRequestHandler<GetLookupUserQuery, IEnumerable<GetLookupUserQueryItemDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetLookupUserHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<GetLookupUserQueryItemDto>> Handle(GetLookupUserQuery request, CancellationToken cancellationToken)
    {
        // Fetch all active user records ordered by full name ascending.
        IEnumerable<User> users = await _userRepository.GetAllAsync(
            predicate: x => x.IsActive,
            orderBy: x => x.OrderByDescending(x => x.Name),
            cancellationToken: cancellationToken);

        // Map the result to the lightweight lookup DTO.
        return _mapper.Map<IEnumerable<GetLookupUserQueryItemDto>>(users);
    }
}