using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserRoles.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserRoles.Commands.Delete;

public class DeleteUserRoleHandler : IRequestHandler<DeleteUserRoleCommand, DeleteUserRoleResponse>
{
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly UserRoleBusinessRules _userRoleBusinessRules;
    private readonly IMapper _mapper;

    public DeleteUserRoleHandler(
        IUserRoleRepository userRoleRepository,
        UserRoleBusinessRules userRoleBusinessRules,
        IMapper mapper)
    {
        _userRoleRepository = userRoleRepository;
        _userRoleBusinessRules = userRoleBusinessRules;
        _mapper = mapper;
    }

    public async Task<DeleteUserRoleResponse> Handle(DeleteUserRoleCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user role assignment record exists.
        UserRole userRole = await _userRoleBusinessRules.MustBeByIdAsync(request.Id, cancellationToken);

        // Delete the user role assignment.
        await _userRoleRepository.DeleteAsync(userRole, isPermanent: true, cancellationToken: cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<DeleteUserRoleResponse>(userRole);
    }
}