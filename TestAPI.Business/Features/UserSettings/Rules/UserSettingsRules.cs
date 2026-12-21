using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserSettings.Exceptions;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.UserSettings.Rules;

/// <summary>
/// Encapsulates the business rules governing UserSetting entities —
/// existence checks and uniqueness constraints — keeping handlers
/// focused on orchestration rather than validation logic.
/// </summary>
[BusinessRule]
public class UserSettingBusinessRules
{
    private readonly IUserSettingRepository _userSettingRepository;
    private readonly ILocalizationService _localizationService;

    public UserSettingBusinessRules(IUserSettingRepository userSettingRepository, ILocalizationService localizationService)
    {
        _userSettingRepository = userSettingRepository;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Ensures a user setting with the given id exists, returning it if so.
    /// </summary>
    /// <exception cref="UserSettingNotFoundException">Thrown when no matching setting is found.</exception>
    public async Task<UserSetting> MustExistByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        UserSetting? userSetting = await _userSettingRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
        if (userSetting is null)
            throw new UserSettingNotFoundException(_localizationService.Translate("Exceptions.UserSetting.NotFound"));

        return userSetting;
    }

    /// <summary>
    /// Ensures the user does not already have a setting with the given key,
    /// and that the provided value is not null or whitespace.
    /// </summary>
    /// <exception cref="DuplicateUserSettingException">Thrown when the key already exists for the user.</exception>
    /// <exception cref="InvalidUserSettingValueException">Thrown when the value is empty.</exception>
    public async Task CannotHaveDuplicateKeyAsync(Guid userId, UserSettingKeyType key, string value, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidUserSettingValueException(_localizationService.Translate("Exceptions.UserSetting.InvalidValue"));

        bool exists = await _userSettingRepository.AnyAsync(
            predicate: x => x.UserId == userId && x.Key == key && x.Value.ToLower() == value.ToLower(),
            cancellationToken: cancellationToken);

        if (exists)
            throw new DuplicateUserSettingException(_localizationService.Translate("Exceptions.UserSetting.DuplicateKey"));
    }
    
    /// <summary>
    /// Ensures the requesting user is the owner of the setting.
    /// </summary>
    /// <exception cref="UnauthorizedUserSettingAccessException">Thrown when the user is not the owner.</exception>
    public void MustBeOwner(UserSetting userSetting, Guid currentUserId)
    {
        if (userSetting.UserId != currentUserId)
            throw new UnauthorizedUserSettingAccessException(_localizationService.Translate("Exceptions.UserSetting.Unauthorized"));
    }
}