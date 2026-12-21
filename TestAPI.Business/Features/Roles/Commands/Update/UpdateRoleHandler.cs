using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Roles.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Commands.Update;

public class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand, UpdateRoleResponse>
{
    private readonly IMapper _mapper;
    private readonly IRoleRepository _roleRepository;
    private readonly RoleBusinessRules _roleBusinessRules;

    public UpdateRoleHandler(
        IMapper mapper,
        IRoleRepository roleRepository,
        RoleBusinessRules roleBusinessRules
    )
    {
        _mapper = mapper;
        _roleRepository = roleRepository;
        _roleBusinessRules = roleBusinessRules;
    }

    public async Task<UpdateRoleResponse> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        // Ensure the role record exists.
        Role role = await _roleBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Set previous state for auditable
        request.PreviousState = new { role.Key, role.Description };
        
        // Ensure the new key is not already taken by another role.
        if (role.Key != request.Key) await _roleBusinessRules.CannotBeDuplicateKeyAsync(request.Key, cancellationToken);

        // Apply the updated fields to the role entity.
        role.Key = request.Key;
        role.Description = request.Description;

        await _roleRepository.UpdateAsync(role, cancellationToken);
        
        // Set Current State for auditable
        request.CurrentState = new { role.Key, role.Description };

        // Return the mapped response DTO.
        return _mapper.Map<UpdateRoleResponse>(role);
    }
}