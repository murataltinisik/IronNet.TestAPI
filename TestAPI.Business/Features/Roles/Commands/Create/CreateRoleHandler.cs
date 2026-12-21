using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Roles.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Commands.Create;

public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, CreateRoleResponse>
{
    private readonly IRoleRepository _roleRepository;
    private readonly RoleBusinessRules _roleBusinessRules;
    private readonly IMapper _mapper;

    public CreateRoleHandler(
        IRoleRepository roleRepository,
        RoleBusinessRules roleBusinessRules,
        IMapper mapper)
    {
        _roleRepository = roleRepository;
        _roleBusinessRules = roleBusinessRules;
        _mapper = mapper;
    }

    public async Task<CreateRoleResponse> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        // Ensure no duplicate role key exists.
        await _roleBusinessRules.CannotBeDuplicateKeyAsync(request.Key, cancellationToken);

        // Map the command to the entity and persist it.
        Role role = _mapper.Map<Role>(request);
        await _roleRepository.AddAsync(role, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateRoleResponse>(role);
    }
}