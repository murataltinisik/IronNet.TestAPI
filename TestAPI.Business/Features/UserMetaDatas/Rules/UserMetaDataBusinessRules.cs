using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserMetaDatas.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserMetaDatas.Rules;

/// <summary>
/// Encapsulates the business rules governing UserMetaData entities —
/// existence checks, ownership validation, and uniqueness constraints —
/// keeping handlers focused on orchestration rather than validation logic.
/// </summary>
[BusinessRule]
public class UserMetaDataBusinessRules
{
    private readonly IUserMetaDataRepository _userMetaDataRepository;
    private readonly ILocalizationService _localizationService;

    public UserMetaDataBusinessRules(IUserMetaDataRepository userMetaDataRepository, ILocalizationService localizationService)
    {
        _userMetaDataRepository = userMetaDataRepository;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Ensures a user metadata entry with the given id exists, returning it if so.
    /// </summary>
    /// <exception cref="UserMetaDataNotFoundException">Thrown when no matching entry is found.</exception>
    public async Task<UserMetaData> MustExistByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        UserMetaData? userMetaData = await _userMetaDataRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
        if (userMetaData is null)
            throw new UserMetaDataNotFoundException(_localizationService.Translate("Exceptions.UserMetaData.NotFound"));

        return userMetaData;
    }

    /// <summary>
    /// Ensures the user does not already have a metadata entry with the given key.
    /// </summary>
    /// <exception cref="DuplicateUserMetaDataException">Thrown when the key already exists for the user.</exception>
    public async Task CannotHaveDuplicateKeyAsync(Guid userId, Guid metaDataKeyId, CancellationToken cancellationToken = default)
    {
        bool exists = await _userMetaDataRepository.AnyAsync(
            predicate: x => x.UserId == userId && x.MetaDataKeyId == metaDataKeyId,
            cancellationToken: cancellationToken);

        if (exists)
            throw new DuplicateUserMetaDataException(_localizationService.Translate("Exceptions.UserMetaData.DuplicateKey"));
    }
}