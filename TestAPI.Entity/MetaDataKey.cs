using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Defines a named metadata key that can be associated with users.
/// Keys are managed centrally and reused across multiple user metadata entries.
/// Examples: "profile_picture_url", "bio", "website", "phone_number".
/// </summary>
public class MetaDataKey : Entity<Guid>
{
    /// <summary>The unique key identifier (e.g. "profile_picture_url").</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>A human-readable description of what this key represents.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Navigation property to the user metadata entries using this key.</summary>
    public ICollection<UserMetaData> UserMetaDatas { get; set; } = [];
}