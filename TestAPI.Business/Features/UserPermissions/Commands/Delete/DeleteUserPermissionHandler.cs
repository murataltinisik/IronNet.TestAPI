using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserPermissions.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserPermissions.Commands.Delete;

public class DeleteUserPermissionHandler : IRequestHandler<DeleteUserPermissionCommand, DeleteUserPermissionResponse>
{
    private readonly IUserPermissionRepository _userPermissionRepository;
    private readonly UserPermissionBusinessRules _userPermissionBusinessRules;
    private readonly IMapper _mapper;

    public DeleteUserPermissionHandler(
        IUserPermissionRepository userPermissionRepository,
        UserPermissionBusinessRules userPermissionBusinessRules,
        IMapper mapper)
    {
        _userPermissionRepository = userPermissionRepository;
        _userPermissionBusinessRules = userPermissionBusinessRules;
        _mapper = mapper;
    }

    public async Task<DeleteUserPermissionResponse> Handle(DeleteUserPermissionCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user Permission assignment record exists.
        UserPermission userPermission = await _userPermissionBusinessRules.MustBeByIdAsync(request.Id, cancellationToken);

        // Delete the user Permission assignment.
        await _userPermissionRepository.DeleteAsync(userPermission, isPermanent: true, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<DeleteUserPermissionResponse>(userPermission);
    }
}