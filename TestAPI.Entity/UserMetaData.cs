using IronNet.Core.Attributes;
using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Stores a single metadata value for a user, linked to a predefined key.
/// Allows flexible, extensible user profile data without schema changes.
/// </summary>
public class UserMetaData : Entity<Guid>
{
    /// <summary>The id of the user this metadata belongs to.</summary>
    [DataSubject]
    public Guid UserId { get; set; }

    /// <summary>The id of the metadata key defining what this value represents.</summary>
    public Guid MetaDataKeyId { get; set; }

    /// <summary>The metadata value stored as a plain string or serialized JSON.</summary>
    [PersonalData]
    public string Value { get; set; } = string.Empty;

    /// <summary>Navigation property to the owning user.</summary>
    public User User { get; set; } = null!;

    /// <summary>Navigation property to the metadata key definition.</summary>
    public MetaDataKey MetaDataKey { get; set; } = null!;
}