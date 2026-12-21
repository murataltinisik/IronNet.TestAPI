using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Commands.Delete;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, DeleteUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly IMapper _mapper;

    public DeleteUserHandler(
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
        _mapper = mapper;
    }

    public async Task<DeleteUserResponse> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user record exists.
        User user = await _userBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Soft delete the user record.
        await _userRepository.DeleteAsync(user, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<DeleteUserResponse>(user);
    }
}