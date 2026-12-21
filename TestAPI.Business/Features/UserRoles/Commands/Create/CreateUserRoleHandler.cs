using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Roles.Rules;
using TestAPI.Business.Features.UserRoles.Rules;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserRoles.Commands.Create;

public class CreateUserRoleHandler : IRequestHandler<CreateUserRoleCommand, CreateUserRoleResponse>
{
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly RoleBusinessRules _roleBusinessRules;
    private readonly UserRoleBusinessRules _userRoleBusinessRules;
    private readonly IMapper _mapper;

    public CreateUserRoleHandler(
        IUserRoleRepository userRoleRepository,
        UserBusinessRules userBusinessRules,
        RoleBusinessRules roleBusinessRules,
        UserRoleBusinessRules userRoleBusinessRules,
        IMapper mapper)
    {
        _userRoleRepository = userRoleRepository;
        _userBusinessRules = userBusinessRules;
        _roleBusinessRules = roleBusinessRules;
        _userRoleBusinessRules = userRoleBusinessRules;
        _mapper = mapper;
    }

    public async Task<CreateUserRoleResponse> Handle(CreateUserRoleCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user exists.
        await _userBusinessRules.MustBeByIdAsync(request.UserId, cancellationToken: cancellationToken);

        // Ensure the role exists.
        await _roleBusinessRules.MustBeByIdAsync(request.RoleId, cancellationToken: cancellationToken);

        // Ensure the user does not already have this role assigned.
        await _userRoleBusinessRules.CannotBeDuplicateAsync(request.UserId, request.RoleId, cancellationToken);

        // Create and persist the user role assignment.
        UserRole userRole = _mapper.Map<UserRole>(request);
        await _userRoleRepository.AddAsync(userRole, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateUserRoleResponse>(userRole);
    }
}