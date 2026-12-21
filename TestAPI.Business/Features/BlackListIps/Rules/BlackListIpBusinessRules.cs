using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.BlackListIps.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.BlackListIps.Rules;

[BusinessRule]
public class BlackListIpBusinessRules
{
    private readonly ILocalizationService _localizationService;
    private readonly IBlacklistedIpRepository _blacklistedIpRepository;

    public BlackListIpBusinessRules(ILocalizationService localizationService, IBlacklistedIpRepository blacklistedIpRepository)
    {
        _blacklistedIpRepository = blacklistedIpRepository;
        _localizationService = localizationService;
    }

    /// <summary>Retrieves a blacklisted IP by ID, optionally including soft-deleted records. Throws if not found.</summary>
    public async Task<BlacklistedIp> MustBeByIdAsync(Guid id, bool withDeleted = false, CancellationToken cancellationToken = default)
    {
        // Fetch the record by ID, with optional support for soft-deleted entries.
        BlacklistedIp? data = await _blacklistedIpRepository.GetByIdAsync(id, withDeleted, cancellationToken: cancellationToken);

        if (data is null)
            throw new BlackListIpNotFoundException(_localizationService.Translate("Exceptions.BlackListIp.NotFound"));

        return data;
    }

    /// <summary>Ensures no active blacklisted IP record already exists with the given IP address. Throws if a duplicate is found.</summary>
    public async Task CannotBeDuplicateByIpAsync(string ip, CancellationToken cancellationToken = default)
    {
        // Check for an existing record with the same IP address.
        BlacklistedIp? data = await _blacklistedIpRepository.GetSingleAsync(predicate: x => x.IpAddress == ip, cancellationToken: cancellationToken);

        if (data is not null)
            throw new BlackListIpAlreadyExistsException(_localizationService.Translate("Exceptions.BlackListIp.AlreadyExists"));
    }

    /// <summary>Ensures the given blacklisted IP record is soft-deleted before allowing a restore operation. Throws if it is not deleted.</summary>
    public void MustBeDeleted(BlacklistedIp blacklistedIp)
    {
        // The record must be soft-deleted in order to be eligible for restoration.
        if (!blacklistedIp.IsDeleted)
            throw new BlackListIpNotDeletedException(_localizationService.Translate("Exceptions.BlackListIp.NotDeleted"));
    }
}