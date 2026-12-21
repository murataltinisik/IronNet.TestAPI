using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.VerificationCodes.Queries.GetPaginateByUser;

/// <summary>
/// Represents a single verification code record returned within a paginated list.
/// </summary>
public class GetPaginateByUserVerificationCodeQueryItemDto
{
    /// <summary>The unique identifier of the verification code record.</summary>
    public Guid Id { get; set; }

    /// <summary>Indicates whether this code has already been consumed.</summary>
    public bool IsUsed { get; set; }

    /// <summary>The UTC datetime after which this code is no longer valid.</summary>
    public DateTime Expiration { get; set; }

    /// <summary>The purpose for which this verification code was issued.</summary>
    public VerificationCodeType Type { get; set; }
}