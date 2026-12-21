using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Roles.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Commands.Delete;

public class DeleteRoleHandler : IRequestHandler<DeleteRoleCommand, DeleteRoleResponse>
{
    private readonly IRoleRepository _roleRepository;
    private readonly RoleBusinessRules _roleBusinessRules;
    private readonly IMapper _mapper;

    public DeleteRoleHandler(
        IRoleRepository roleRepository,
        RoleBusinessRules roleBusinessRules,
        IMapper mapper)
    {
        _roleRepository = roleRepository;
        _roleBusinessRules = roleBusinessRules;
        _mapper = mapper;
    }

    public async Task<DeleteRoleResponse> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        // Ensure the role record exists.
        Role role = await _roleBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Soft delete the role record.
        await _roleRepository.DeleteAsync(role, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<DeleteRoleResponse>(role);
    }
}