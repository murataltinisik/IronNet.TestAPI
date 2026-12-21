using TestAPI.Entity.Enums;

namespace TestAPI.Business.DataAccess.Services.Abstractions;

public interface IVerificationCodeService
{
    /// <summary>
    /// Generates a new verification code for the specified user and purpose,
    /// persists it to the data store, and returns the plain-text code.
    /// Any previously unused codes of the same type for this user are invalidated.
    /// </summary>
    Task<string> GenerateAsync(Guid userId, int length, VerificationCodeType type, CancellationToken ct);

    /// <summary>
    /// Validates the given code against the stored record for the specified user and purpose.
    /// Returns <c>true</c> if the code exists, has not been used, and has not expired; otherwise <c>false</c>.
    /// </summary>
    Task<bool> ValidateAsync(Guid userId, string code, VerificationCodeType type, CancellationToken ct);

    /// <summary>
    /// Marks the specified verification code as consumed so it cannot be reused.
    /// Should be called immediately after a successful <see cref="ValidateAsync"/> check.
    /// </summary>
    Task ConsumeAsync(Guid userId, string code, VerificationCodeType type, CancellationToken ct);

    /// <summary>
    /// Validates the code for the given user and type, then marks it as consumed in a single atomic step.
    /// Throws if the code is invalid, expired, or already consumed.
    /// </summary>
    Task ValidateAndConsumeAsync(Guid userId, string code, VerificationCodeType type, CancellationToken cancellationToken = default);
}