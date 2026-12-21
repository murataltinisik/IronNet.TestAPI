using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Permissions.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Rules;

[BusinessRule]
public class PermissionBusinessRules
{
    // Repository for performing database operations on Permission records.
    private readonly IPermissionRepository _permissionRepository;

    // Service used to retrieve localized exception and error messages.
    private readonly ILocalizationService _localizationService;

    public PermissionBusinessRules(IPermissionRepository permissionRepository, ILocalizationService localizationService)
    {
        _permissionRepository = permissionRepository;
        _localizationService = localizationService;
    }

    /// <summary>Retrieves a Permission by ID. Throws if not found.</summary>
    public async Task<Permission> MustBeByIdAsync(Guid id, bool withDeleted = false, CancellationToken cancellationToken = default)
    {
        // Fetch the Permission record by its unique identifier.
        Permission? Permission = await _permissionRepository.GetByIdAsync(id, withDeleted, cancellationToken: cancellationToken);

        if (Permission is null)
            throw new PermissionNotFoundException(_localizationService.Translate("Exceptions.Permission.NotFound"));

        return Permission;
    }
    
    /// <summary>Ensures the given Permission is soft-deleted before allowing a restore operation. Throws if it is not deleted.</summary>
    public void MustBeDeleted(Permission permission)
    {
        // The record must be soft-deleted in order to be eligible for restoration.
        if (!permission.IsDeleted)
            throw new PermissionNotDeletedException(_localizationService.Translate("Exceptions.Permission.NotDeleted"));
    }

    /// <summary>Ensures no Permission with the given key already exists. Throws if a duplicate is found.</summary>
    public async Task CannotBeDuplicateKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        // Check for an existing Permission with the same key.
        Permission? permission = await _permissionRepository.GetSingleAsync(predicate: x => x.Key == key, cancellationToken: cancellationToken);

        if (permission is not null)
            throw new PermissionAlreadyExistsException(_localizationService.Translate("Exceptions.Permission.AlreadyExists"));
    }
}