using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Permissions.Rules;
using TestAPI.Business.Features.UserPermissions.Rules;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserPermissions.Commands.Create;

public class CreateUserPermissionHandler : IRequestHandler<CreateUserPermissionCommand, CreateUserPermissionResponse>
{
    private readonly IUserPermissionRepository _userPermissionRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly PermissionBusinessRules _PermissionBusinessRules;
    private readonly UserPermissionBusinessRules _userPermissionBusinessRules;
    private readonly IMapper _mapper;

    public CreateUserPermissionHandler(
        IUserPermissionRepository userPermissionRepository,
        UserBusinessRules userBusinessRules,
        PermissionBusinessRules PermissionBusinessRules,
        UserPermissionBusinessRules userPermissionBusinessRules,
        IMapper mapper)
    {
        _userPermissionRepository = userPermissionRepository;
        _userBusinessRules = userBusinessRules;
        _PermissionBusinessRules = PermissionBusinessRules;
        _userPermissionBusinessRules = userPermissionBusinessRules;
        _mapper = mapper;
    }

    public async Task<CreateUserPermissionResponse> Handle(CreateUserPermissionCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user exists.
        await _userBusinessRules.MustBeByIdAsync(request.UserId, cancellationToken: cancellationToken);

        // Ensure the Permission exists.
        await _PermissionBusinessRules.MustBeByIdAsync(request.PermissionId, cancellationToken: cancellationToken);

        // Ensure the user does not already have this Permission assigned.
        await _userPermissionBusinessRules.CannotBeDuplicateAsync(request.UserId, request.PermissionId, cancellationToken);

        // Create and persist the user Permission assignment.
        UserPermission userPermission = _mapper.Map<UserPermission>(request);
        await _userPermissionRepository.AddAsync(userPermission, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateUserPermissionResponse>(userPermission);
    }
}