using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Permissions.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Commands.Create;

public class CreatePermissionHandler : IRequestHandler<CreatePermissionCommand, CreatePermissionResponse>
{
    private readonly IPermissionRepository _PermissionRepository;
    private readonly PermissionBusinessRules _PermissionBusinessRules;
    private readonly IMapper _mapper;

    public CreatePermissionHandler(
        IPermissionRepository PermissionRepository,
        PermissionBusinessRules PermissionBusinessRules,
        IMapper mapper)
    {
        _PermissionRepository = PermissionRepository;
        _PermissionBusinessRules = PermissionBusinessRules;
        _mapper = mapper;
    }

    public async Task<CreatePermissionResponse> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        // Ensure no duplicate Permission key exists.
        await _PermissionBusinessRules.CannotBeDuplicateKeyAsync(request.Key, cancellationToken);

        // Map the command to the entity and persist it.
        Permission permission = _mapper.Map<Permission>(request);
        await _PermissionRepository.AddAsync(permission, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreatePermissionResponse>(permission);
    }
}