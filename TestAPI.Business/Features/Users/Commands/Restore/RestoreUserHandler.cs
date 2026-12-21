using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Commands.Restore;

public class RestoreUserHandler : IRequestHandler<RestoreUserCommand, RestoreUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly IMapper _mapper;

    public RestoreUserHandler(
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
        _mapper = mapper;
    }

    public async Task<RestoreUserResponse> Handle(RestoreUserCommand request, CancellationToken cancellationToken)
    {
        // Fetch the user including soft-deleted records.
        User user = await _userBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken, withDeleted: true);

        // Ensure the user is currently soft-deleted before restoring.
        _userBusinessRules.MustBeDeleted(user);

        // Restore the soft-deleted user record.
        await _userRepository.RestoreAsync(user, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<RestoreUserResponse>(user);
    }
}