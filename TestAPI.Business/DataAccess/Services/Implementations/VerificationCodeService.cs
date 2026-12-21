using System.Linq.Expressions;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.VerificationCodes.Exceptions;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.DataAccess.Services.Implementations;

public class VerificationCodeService : IVerificationCodeService
{
    private readonly IRandomStringService _randomStringService;
    private readonly ILocalizationService _localizationService;
    private readonly IVerificationCodeRepository _verificationCodeRepository;

    public VerificationCodeService(
        IRandomStringService randomStringService,
        IVerificationCodeRepository verificationCodeRepository,
        ILocalizationService localizationService)
    {
        _randomStringService = randomStringService;
        _verificationCodeRepository = verificationCodeRepository;
        _localizationService = localizationService;
    }

    // Builds the predicate that matches an active, unused, non-expired code.
    // Reused across Validate, Consume and ValidateAndConsume to avoid duplication.
    private static Expression<Func<VerificationCode, bool>> ActiveCode(Guid userId, string code, VerificationCodeType type)
        => x => x.UserId == userId &&
                x.Code == code &&
                x.Type == type &&
                !x.IsUsed &&
                x.Expiration > DateTime.UtcNow;

    public async Task<string> GenerateAsync(Guid userId, int length, VerificationCodeType type, CancellationToken ct)
    {
        // Invalidate all existing unused codes for this user and type
        // to ensure only one active code exists at a time.
        IEnumerable<VerificationCode> existingCodes = await _verificationCodeRepository.GetAllAsync(
            predicate: x => x.UserId == userId && x.Type == type && !x.IsUsed,
            cancellationToken: ct);

        if (existingCodes.Any())
            await _verificationCodeRepository.DeleteRangeAsync(existingCodes, cancellationToken: ct);

        // Generate a cryptographically secure numeric code.
        string code = _randomStringService.GenerateNumeric(length);

        await _verificationCodeRepository.AddAsync(new VerificationCode
        {
            Code = code,
            Type = type,
            UserId = userId,
            // Code expires in 2 minutes from the moment of generation.
            Expiration = DateTime.UtcNow.AddMinutes(2),
        }, ct);

        return code;
    }

    public async Task<bool> ValidateAsync(Guid userId, string code, VerificationCodeType type, CancellationToken ct)
    {
        // Check that a matching code exists for this user, has not been used,
        // and has not yet passed its expiration time.
        return await _verificationCodeRepository.AnyAsync(
            predicate: ActiveCode(userId, code, type),
            cancellationToken: ct);
    }

    public async Task ConsumeAsync(Guid userId, string code, VerificationCodeType type, CancellationToken ct)
    {
        VerificationCode? verificationCode = await _verificationCodeRepository.GetSingleAsync(
            predicate: ActiveCode(userId, code, type),
            cancellationToken: ct);

        // If no valid code is found, there is nothing to consume.
        // This guard prevents silent failures when ConsumeAsync is called
        // without a prior ValidateAsync check.
        if (verificationCode is null)
            return;

        // Mark the code as consumed so it cannot be reused.
        verificationCode.IsUsed = true;
        await _verificationCodeRepository.UpdateAsync(verificationCode, ct);
    }

    public async Task ValidateAndConsumeAsync(Guid userId, string code, VerificationCodeType type, CancellationToken cancellationToken = default)
    {
        VerificationCode? verificationCode = await _verificationCodeRepository.GetSingleAsync(
            predicate: ActiveCode(userId, code, type),
            cancellationToken: cancellationToken);

        if (verificationCode is null)
            throw new InvalidVerificationCodeException(
                _localizationService.Translate("Exceptions.VerificationCode.InvalidOrExpired"));
        
        // Mark the code as consumed so it can't be reused.
        verificationCode.IsUsed = true;
        await _verificationCodeRepository.UpdateAsync(verificationCode, cancellationToken);
    }
}