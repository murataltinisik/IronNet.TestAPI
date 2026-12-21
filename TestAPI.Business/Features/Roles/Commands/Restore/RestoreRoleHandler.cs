using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Roles.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Commands.Restore;

public class RestoreRoleHandler : IRequestHandler<RestoreRoleCommand, RestoreRoleResponse>
{
    private readonly IRoleRepository _roleRepository;
    private readonly RoleBusinessRules _roleBusinessRules;
    private readonly IMapper _mapper;

    public RestoreRoleHandler(
        IRoleRepository roleRepository,
        RoleBusinessRules roleBusinessRules,
        IMapper mapper)
    {
        _roleRepository = roleRepository;
        _roleBusinessRules = roleBusinessRules;
        _mapper = mapper;
    }

    public async Task<RestoreRoleResponse> Handle(RestoreRoleCommand request, CancellationToken cancellationToken)
    {
        // Fetch the role including soft-deleted records.
        Role role = await _roleBusinessRules.MustBeByIdAsync(request.Id, withDeleted: true, cancellationToken: cancellationToken);

        // Ensure the role is currently soft-deleted before restoring.
        _roleBusinessRules.MustBeDeleted(role);

        // Restore the soft-deleted role record.
        await _roleRepository.RestoreAsync(role, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<RestoreRoleResponse>(role);
    }
}