using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Permissions.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Commands.Restore;

public class RestorePermissionHandler : IRequestHandler<RestorePermissionCommand, RestorePermissionResponse>
{
    private readonly IPermissionRepository _PermissionRepository;
    private readonly PermissionBusinessRules _PermissionBusinessRules;
    private readonly IMapper _mapper;

    public RestorePermissionHandler(
        IPermissionRepository PermissionRepository,
        PermissionBusinessRules PermissionBusinessRules,
        IMapper mapper)
    {
        _PermissionRepository = PermissionRepository;
        _PermissionBusinessRules = PermissionBusinessRules;
        _mapper = mapper;
    }

    public async Task<RestorePermissionResponse> Handle(RestorePermissionCommand request, CancellationToken cancellationToken)
    {
        // Fetch the Permission including soft-deleted records.
        Permission permission = await _PermissionBusinessRules.MustBeByIdAsync(request.Id, withDeleted: true, cancellationToken: cancellationToken);

        // Ensure the Permission is currently soft-deleted before restoring.
        _PermissionBusinessRules.MustBeDeleted(permission);

        // Restore the soft-deleted Permission record.
        await _PermissionRepository.RestoreAsync(permission, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<RestorePermissionResponse>(permission);
    }
}