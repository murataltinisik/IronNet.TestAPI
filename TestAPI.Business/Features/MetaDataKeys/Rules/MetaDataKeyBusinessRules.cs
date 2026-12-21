using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.MetaDataKeys.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Rules;

/// <summary>
/// Encapsulates the business rules governing MetaDataKey entities —
/// existence checks and uniqueness constraints — keeping handlers
/// focused on orchestration rather than validation logic.
/// </summary>
[BusinessRule]
public class MetaDataKeyBusinessRules
{
    private readonly IMetaDataKeyRepository _metaDataKeyRepository;
    private readonly ILocalizationService _localizationService;

    public MetaDataKeyBusinessRules(IMetaDataKeyRepository metaDataKeyRepository, ILocalizationService localizationService)
    {
        _metaDataKeyRepository = metaDataKeyRepository;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Ensures a metadata key with the given id exists, returning it if so.
    /// </summary>
    /// <exception cref="MetaDataKeyNotFoundException">Thrown when no matching key is found.</exception>
    public async Task<MetaDataKey> MustExistByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MetaDataKey? metaDataKey = await _metaDataKeyRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
        if (metaDataKey is null)
            throw new MetaDataKeyNotFoundException(_localizationService.Translate("Exceptions.MetaDataKey.NotFound"));

        return metaDataKey;
    }

    /// <summary>
    /// Ensures no other metadata key already uses the given key string.
    /// </summary>
    /// <exception cref="DuplicateMetaDataKeyException">Thrown when the key already exists.</exception>
    public async Task CannotBeDuplicateKeyAsync(string key, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        bool exists = await _metaDataKeyRepository.AnyAsync(
            predicate: x => x.Key == key && x.Id != excludeId,
            cancellationToken: cancellationToken);

        if (exists)
            throw new DuplicateMetaDataKeyException(_localizationService.Translate("Exceptions.MetaDataKey.DuplicateKey"));
    }
    
    /// <summary>
    /// Ensures the metadata key is soft-deleted before allowing a restore operation.
    /// </summary>
    /// <exception cref="MetaDataKeyNotDeletedException">Thrown when the key is not deleted.</exception>
    public async Task<MetaDataKey> MustBeDeletedByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MetaDataKey? metaDataKey = await _metaDataKeyRepository.GetByIdAsync(id, withDeleted: true, cancellationToken: cancellationToken);
        if (metaDataKey is null)
            throw new MetaDataKeyNotFoundException(_localizationService.Translate("Exceptions.MetaDataKey.NotFound"));

        if (!metaDataKey.IsDeleted)
            throw new MetaDataKeyNotDeletedException(_localizationService.Translate("Exceptions.MetaDataKey.NotDeleted"));

        return metaDataKey;
    }
}