using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserRoles.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserRoles.Rules;

[BusinessRule]
public class UserRoleBusinessRules
{
    // Repository for performing database operations on user role records.
    private readonly IUserRoleRepository _userRoleRepository;

    // Service used to retrieve localized exception and error messages.
    private readonly ILocalizationService _localizationService;

    public UserRoleBusinessRules(IUserRoleRepository userRoleRepository, ILocalizationService localizationService)
    {
        _userRoleRepository = userRoleRepository;
        _localizationService = localizationService;
    }

    /// <summary>Retrieves a user role assignment by ID. Throws if not found.</summary>
    public async Task<UserRole> MustBeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Fetch the user role assignment record by its unique identifier.
        UserRole? userRole = await _userRoleRepository.GetByIdAsync(id, cancellationToken: cancellationToken);

        if (userRole is null)
            throw new UserRoleNotFoundException(_localizationService.Translate("Exceptions.UserRole.NotFound"));

        return userRole;
    }

    /// <summary>Ensures the user does not already have the given role assigned. Throws if a duplicate is found.</summary>
    public async Task CannotBeDuplicateAsync(Guid userId, Guid roleId, CancellationToken cancellationToken = default)
    {
        // Check for an existing assignment with the same user and role combination.
        UserRole? userRole = await _userRoleRepository.GetSingleAsync(
            predicate: x => x.UserId == userId && x.RoleId == roleId,
            cancellationToken: cancellationToken);

        if (userRole is not null)
            throw new UserRoleAlreadyExistsException(_localizationService.Translate("Exceptions.UserRole.AlreadyExists"));
    }
}