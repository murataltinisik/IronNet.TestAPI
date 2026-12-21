using AutoMapper;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Commands.Create;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, CreateUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly IHashService _hashService;
    private readonly IMapper _mapper;

    public CreateUserHandler(
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules,
        IHashService hashService,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
        _hashService = hashService;
        _mapper = mapper;
    }

    public async Task<CreateUserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Ensure no duplicate email exists.
        await _userBusinessRules.CannotBeDuplicateEmailAsync(request.Email, cancellationToken: cancellationToken);

        // Ensure no duplicate username exists.
        await _userBusinessRules.CannotBeDuplicateUsernameAsync(request.Username, cancellationToken: cancellationToken);

        // Map the command to the entity and hash the password before storage.
        User user = _mapper.Map<User>(request);
        user.Password = _hashService.Hash(request.Password);
        await _userRepository.AddAsync(user, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateUserResponse>(user);
    }
}