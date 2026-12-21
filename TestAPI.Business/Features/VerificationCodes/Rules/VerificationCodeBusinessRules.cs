using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.VerificationCodes.Exceptions;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.VerificationCodes.Rules;

[BusinessRule]
public class VerificationCodeBusinessRules
{
    private readonly ILocalizationService _localizationService;
    private readonly IVerificationCodeRepository _verificationCodeRepository;

    public VerificationCodeBusinessRules(
        ILocalizationService localizationService,
        IVerificationCodeRepository verificationCodeRepository
    )
    {
        _verificationCodeRepository = verificationCodeRepository;
        _localizationService = localizationService;
    }
    
    /// <summary>
    /// Ensures the given verification code is valid for the specified user and purpose.
    /// Throws if the code does not exist, has already been used, or has expired.
    /// </summary>
    /// <exception cref="InvalidVerificationCodeException">
    /// Thrown when the code is invalid, expired, or already consumed.
    /// </exception>
    public async Task MustBeValidAsync(Guid userId, string code, VerificationCodeType type, CancellationToken cancellationToken)
    {
        bool isValid = await _verificationCodeRepository.AnyAsync(
            predicate: x => x.UserId == userId
                            && x.Code == code
                            && x.Type == type
                            && !x.IsUsed
                            && x.Expiration > DateTime.UtcNow,
            cancellationToken: cancellationToken);

        if (!isValid)
            throw new InvalidVerificationCodeException(
                _localizationService.Translate("Exceptions.Auth.InvalidVerificationCode"));
    }
}