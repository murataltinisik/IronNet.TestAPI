using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Permissions.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Commands.Update;

public class UpdatePermissionHandler : IRequestHandler<UpdatePermissionCommand, UpdatePermissionResponse>
{
    private readonly IMapper _mapper;
    private readonly IPermissionRepository _permissionRepository;
    private readonly PermissionBusinessRules _permissionBusinessRules;

    public UpdatePermissionHandler(
        IMapper mapper,
        IPermissionRepository permissionRepository,
        PermissionBusinessRules permissionBusinessRules
    )
    {
        _mapper = mapper;
        _permissionRepository = permissionRepository;
        _permissionBusinessRules = permissionBusinessRules;
    }

    public async Task<UpdatePermissionResponse> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        // Ensure the Permission record exists.
        Permission permission = await _permissionBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Set previous state for auditable
        request.PreviousState = new { permission.Key, permission.Description };
        
        // Ensure the new key is not already taken by another Permission.
        if (permission.Key != request.Key) await _permissionBusinessRules.CannotBeDuplicateKeyAsync(request.Key, cancellationToken);

        // Apply the updated fields to the Permission entity.
        permission.Key = request.Key;
        permission.Description = request.Description;

        await _permissionRepository.UpdateAsync(permission, cancellationToken);
        
        // Set Current State for auditable
        request.CurrentState = new { permission.Key, permission.Description };

        // Return the mapped response DTO.
        return _mapper.Map<UpdatePermissionResponse>(permission);
    }
}