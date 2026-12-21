using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Permissions.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Commands.Delete;

public class DeletePermissionHandler : IRequestHandler<DeletePermissionCommand, DeletePermissionResponse>
{
    private readonly IPermissionRepository _PermissionRepository;
    private readonly PermissionBusinessRules _PermissionBusinessRules;
    private readonly IMapper _mapper;

    public DeletePermissionHandler(
        IPermissionRepository PermissionRepository,
        PermissionBusinessRules PermissionBusinessRules,
        IMapper mapper)
    {
        _PermissionRepository = PermissionRepository;
        _PermissionBusinessRules = PermissionBusinessRules;
        _mapper = mapper;
    }

    public async Task<DeletePermissionResponse> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        // Ensure the Permission record exists.
        Permission permission = await _PermissionBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Soft delete the Permission record.
        await _PermissionRepository.DeleteAsync(permission, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<DeletePermissionResponse>(permission);
    }
}