using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserPermissions.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserPermissions.Rules;

[BusinessRule]
public class UserPermissionBusinessRules
{
    // Repository for performing database operations on user Permission records.
    private readonly IUserPermissionRepository _userPermissionRepository;

    // Service used to retrieve localized exception and error messages.
    private readonly ILocalizationService _localizationService;

    public UserPermissionBusinessRules(IUserPermissionRepository userPermissionRepository, ILocalizationService localizationService)
    {
        _userPermissionRepository = userPermissionRepository;
        _localizationService = localizationService;
    }

    /// <summary>Retrieves a user Permission assignment by ID. Throws if not found.</summary>
    public async Task<UserPermission> MustBeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Fetch the user Permission assignment record by its unique identifier.
        UserPermission? userPermission = await _userPermissionRepository.GetByIdAsync(id, cancellationToken: cancellationToken);

        if (userPermission is null)
            throw new UserPermissionNotFoundException(_localizationService.Translate("Exceptions.UserPermission.NotFound"));

        return userPermission;
    }

    /// <summary>Ensures the user does not already have the given Permission assigned. Throws if a duplicate is found.</summary>
    public async Task CannotBeDuplicateAsync(Guid userId, Guid PermissionId, CancellationToken cancellationToken = default)
    {
        // Check for an existing assignment with the same user and Permission combination.
        UserPermission? userPermission = await _userPermissionRepository.GetSingleAsync(
            predicate: x => x.UserId == userId && x.PermissionId == PermissionId,
            cancellationToken: cancellationToken);

        if (userPermission is not null)
            throw new UserPermissionAlreadyExistsException(_localizationService.Translate("Exceptions.UserPermission.AlreadyExists"));
    }
}