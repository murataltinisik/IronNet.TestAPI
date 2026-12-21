using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Roles.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Rules;

[BusinessRule]
public class RoleBusinessRules
{
    // Repository for performing database operations on role records.
    private readonly IRoleRepository _roleRepository;

    // Service used to retrieve localized exception and error messages.
    private readonly ILocalizationService _localizationService;

    public RoleBusinessRules(IRoleRepository roleRepository, ILocalizationService localizationService)
    {
        _roleRepository = roleRepository;
        _localizationService = localizationService;
    }

    /// <summary>Retrieves a role by ID. Throws if not found.</summary>
    public async Task<Role> MustBeByIdAsync(Guid id, bool withDeleted = false, CancellationToken cancellationToken = default)
    {
        // Fetch the role record by its unique identifier.
        Role? role = await _roleRepository.GetByIdAsync(id, withDeleted, cancellationToken: cancellationToken);

        if (role is null)
            throw new RoleNotFoundException(_localizationService.Translate("Exceptions.Role.NotFound"));

        return role;
    }
    
    /// <summary>Ensures the given role is soft-deleted before allowing a restore operation. Throws if it is not deleted.</summary>
    public void MustBeDeleted(Role role)
    {
        // The record must be soft-deleted in order to be eligible for restoration.
        if (!role.IsDeleted)
            throw new RoleNotDeletedException(_localizationService.Translate("Exceptions.Role.NotDeleted"));
    }

    /// <summary>Ensures no role with the given key already exists. Throws if a duplicate is found.</summary>
    public async Task CannotBeDuplicateKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        // Check for an existing role with the same key.
        Role? role = await _roleRepository.GetSingleAsync(predicate: x => x.Key == key, cancellationToken: cancellationToken);

        if (role is not null)
            throw new RoleAlreadyExistsException(_localizationService.Translate("Exceptions.Role.AlreadyExists"));
    }
}