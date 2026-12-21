using IronNet.Core.Attributes;
using IronNet.Core.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Entity;

// Erased by deleting: an anonymized code row has no use.
[EraseByDeleting]
public class VerificationCode : Entity<Guid>
{
    /// <summary>
    /// The ID of the user this verification code belongs to.
    /// </summary>
    [DataSubject]
    public Guid UserId { get; set; }

    /// <summary>
    /// The verification code sent to the user via email or other channels.
    /// Null if the verification is handled through a tokenized link instead of a plain code.
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Indicates whether this verification code has already been consumed.
    /// Once set to true, the code must not be accepted again.
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// The UTC datetime after which this verification code is no longer valid.
    /// </summary>
    public DateTime Expiration { get; set; }

    /// <summary>
    /// The purpose of this verification code (e.g. email confirmation, password reset, two-factor authentication).
    /// </summary>
    public VerificationCodeType Type { get; set; }
    
    // Navigation Properties
    public User? User { get; set; }
}