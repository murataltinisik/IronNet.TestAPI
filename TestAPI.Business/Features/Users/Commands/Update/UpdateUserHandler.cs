using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Commands.Update;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UpdateUserResponse>
{
    private readonly IMapper _mapper;
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;

    public UpdateUserHandler(
        IMapper mapper,
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules
    )
    {
        _mapper = mapper;
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<UpdateUserResponse> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user record exists.
        User user = await _userBusinessRules.MustBeByIdAsync(request.Id, cancellationToken:cancellationToken);

        // Set previous state for auditable
        request.PreviousState = new { user.Name, user.Surname, user.Username };
        
        // Ensure the new username is not already taken by another user.
        if(request.Username != user.Username) await _userBusinessRules.CannotBeDuplicateUsernameAsync(request.Username, cancellationToken: cancellationToken, excludeId: user.Id);

        // Apply the updated fields to the user entity.
        _mapper.Map(request, user);
        await _userRepository.UpdateAsync(user, cancellationToken);

        // Set Current State for auditable
        request.CurrentState = new { user.Name, user.Surname, user.Username };

        // Return the mapped response DTO.
        return _mapper.Map<UpdateUserResponse>(user);
    }
}