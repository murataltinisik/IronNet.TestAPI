using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Rules;

/// <summary>
/// Encapsulates the business rules governing User entities — existence
/// checks, uniqueness constraints, and account status validations —
/// keeping handlers focused on orchestration rather than validation logic.
/// </summary>
[BusinessRule]
public class UserBusinessRules
{
    private readonly IUserRepository _userRepository;
    private readonly ILocalizationService _localizationService;

    public UserBusinessRules(IUserRepository userRepository, ILocalizationService localizationService)
    {
        _userRepository = userRepository;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Ensures a user with the given id exists, returning it if so.
    /// </summary>
    /// <exception cref="UserNotFoundException">Thrown when no matching user is found.</exception>
    public async Task<User> MustBeByIdAsync(Guid id, bool withDeleted = false, CancellationToken cancellationToken = default)
    {
        User? user = await _userRepository.GetByIdAsync(id, withDeleted, cancellationToken: cancellationToken);
        if (user is null)
            throw new UserNotFoundException(_localizationService.Translate("Exceptions.User.NotFound"));

        return user;
    }

    public async Task<User> MustBeByEmailAsync(string email, CancellationToken cancellationToken)
    {
        User? user = await _userRepository.GetSingleAsync(predicate: x => x.Email == email, cancellationToken: cancellationToken);
        
        if (user is null)
            throw new UserNotFoundException(_localizationService.Translate("Exceptions.User.NotFoundByEmail"));

        return user;
    }

    /// <summary>
    /// Ensures no other user already uses the given email address.
    /// </summary>
    /// <param name="email">The email address to check.</param>
    /// <param name="excludeId">
    /// The id of the user being updated, if any, so a user isn't flagged
    /// as a duplicate of themselves.
    /// </param>
    public async Task CannotBeDuplicateEmailAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        bool exists = await _userRepository.AnyAsync(
            predicate: u => u.Email == email && u.Id != excludeId,
            cancellationToken: cancellationToken);

        if (exists)
            throw new DuplicateUserException(_localizationService.Translate("Exceptions.User.DuplicateEmail"));
    }

    /// <summary>
    /// Ensures no other user already uses the given username.
    /// </summary>
    /// <param name="username">The username to check.</param>
    /// <param name="excludeId">
    /// The id of the user being updated, if any, so a user isn't flagged
    /// as a duplicate of themselves.
    /// </param>
    public async Task CannotBeDuplicateUsernameAsync(string username, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        bool exists = await _userRepository.AnyAsync(
            predicate: u => u.Username == username && u.Id != excludeId,
            cancellationToken: cancellationToken);

        if (exists)
            throw new DuplicateUserException(_localizationService.Translate("Exceptions.User.DuplicateUsername"));
    }

    /// <summary>
    /// Ensures the given user's account is active (not deactivated).
    /// </summary>
    public void MustBeActive(User user)
    {
        if (!user.IsActive)
            throw new UserInactiveException(_localizationService.Translate("Exceptions.User.Inactive"));
    }

    /// <summary>
    /// Ensures the given user's account is not currently locked out.
    /// A lock that has already expired (LockedUntil in the past) is
    /// treated as no longer active.
    /// </summary>
    public void MustNotBeLocked(User user)
    {
        bool isCurrentlyLocked = user.IsLocked && (user.LockedUntil is null || user.LockedUntil > DateTime.UtcNow);

        if (isCurrentlyLocked)
            throw new UserLockedException(_localizationService.Translate("Exceptions.User.Locked"));
    }

    /// <summary>
    /// Ensures the given user has confirmed their email address.
    /// </summary>
    public void MustHaveConfirmedEmail(User user)
    {
        if (!user.IsEmailConfirmed)
            throw new UserEmailNotConfirmedException(_localizationService.Translate("Exceptions.User.EmailNotConfirmed"));
    }
    
    public async Task<User> MustBeUserByUniqueValueAsync(string uniqueValue, CancellationToken cancellationToken)
    {
        bool isEmail = uniqueValue.Contains('@');

        User? user = isEmail
            ? await _userRepository.GetSingleAsync(predicate: u => u.Email == uniqueValue, cancellationToken: cancellationToken)
            : await _userRepository.GetSingleAsync(predicate: u => u.Username == uniqueValue, cancellationToken: cancellationToken);

        if (user is null)
            throw new InvalidCredentialsException(_localizationService.Translate("Exceptions.User.InvalidCredentials"));

        return user;
    }
    
    // Ensures the user account is soft-deleted before allowing a restore operation.
    public void MustBeDeleted(User user)
    {
        if (!user.IsDeleted)
            throw new UserNotDeletedException(_localizationService.Translate("Exceptions.User.NotDeleted"));
    }
}