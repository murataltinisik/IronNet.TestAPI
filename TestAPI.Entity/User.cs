using IronNet.Core.Attributes;
using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Represents an application user account.
/// </summary>
// KVKK/GDPR: the user's own id makes their rows findable for export and erasure.
[DataSubject(nameof(Id))]
public class User : Entity<Guid>
{
    /// <summary>The user's first name.</summary>
    [PersonalData]
    public string Name { get; set; } = string.Empty;

    /// <summary>The user's last name.</summary>
    [PersonalData]
    public string Surname { get; set; } = string.Empty;

    /// <summary>The user's unique username, used for login.</summary>
    // Unique: the column has a unique index, so every erased account needs its own value.
    [PersonalData(ErasureMode.Unique)]
    public string Username { get; set; } = string.Empty;

    /// <summary>The user's unique email address.</summary>
    [SensitiveData]
    [PersonalData(ErasureMode.Unique)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Hashed password (e.g. Argon2id output), never stored in plain text.</summary>
    [SensitiveData]
    public string Password { get; set; } = string.Empty;

    /// <summary>Whether the user has confirmed ownership of their email address.</summary>
    public bool IsEmailConfirmed { get; set; }

    /// <summary>Whether the account is active and allowed to sign in.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Whether the account is currently locked out.</summary>
    public bool IsLocked { get; set; }

    /// <summary>UTC time the lockout ends, if <see cref="IsLocked"/> is true.</summary>
    public DateTime? LockedUntil { get; set; }

    /// <summary>Whether two-factor authentication is enabled for this account.</summary>
    public bool IsTwoFactorEnabled { get; set; }
    
    // Navigation Properties
    public IEnumerable<Backup>? Backups { get; set; }
    public IEnumerable<UserRole>? UserRoles { get; set; }
    public IEnumerable<UserSetting>? UserSettings { get; set; }
    public IEnumerable<UserMetaData>? UserMetaDatas { get; set; }
    public IEnumerable<UserPermission>? UserPermissions { get; set; }
    public IEnumerable<VerificationCode>? VerificationCodes { get; set; }
}