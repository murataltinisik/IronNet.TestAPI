using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.VerificationCodes.Queries.GetPaginate;

/// <summary>
/// Represents a single verification code record returned within a paginated list.
/// </summary>
public class GetPaginateVerificationCodeQueryItemDto
{
    /// <summary>The unique identifier of the verification code record.</summary>
    public Guid Id { get; set; }

    /// <summary>The unique identifier of the user this code belongs to.</summary>
    public Guid UserId { get; set; }

    /// <summary>The first name of the associated user.</summary>
    public string? UserName { get; set; }

    /// <summary>The last name of the associated user.</summary>
    public string? UserSurname { get; set; }

    /// <summary>Indicates whether this code has already been consumed.</summary>
    public bool IsUsed { get; set; }

    /// <summary>The UTC datetime after which this code is no longer valid.</summary>
    public DateTime Expiration { get; set; }

    /// <summary>The purpose for which this verification code was issued.</summary>
    public VerificationCodeType Type { get; set; }
}