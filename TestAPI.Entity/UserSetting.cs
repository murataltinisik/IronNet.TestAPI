using IronNet.Core.Attributes;
using IronNet.Core.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Entity;

/// <summary>
/// Stores a single key/value preference entry for a user.
/// Each row represents one setting; a user may have multiple rows,
/// one per <see cref="UserSettingKeyType"/>.
/// </summary>
public class UserSetting : Entity<Guid>
{
    /// <summary>The user this setting belongs to.</summary>
    [DataSubject]
    public Guid UserId { get; set; }

    /// <summary>The setting key, identifying what preference this row holds.</summary>
    public UserSettingKeyType Key { get; set; }

    /// <summary>The setting value, serialized as a string (plain value or JSON).</summary>
    // Exported, kept on erasure: preferences such as the language say nothing about the person once the account is anonymous.
    [PersonalData(ErasureMode.Keep)]
    public string Value { get; set; } = string.Empty;

    /// <summary>Navigation property to the owning user.</summary>
    public User? User { get; set; }
}