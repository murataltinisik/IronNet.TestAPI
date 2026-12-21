using IronNet.Core.Attributes;
using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Represents a server-to-server API key, used as an alternative
/// authentication mechanism to JWT for integrations that call this API
/// directly (e.g. a partner service, an internal batch job) rather than
/// on behalf of an interactively logged-in user. Checked by
/// ApiKeyVerificationBehavior for requests marked with [AllowApiKey].
/// <para>
/// The key is split into two parts at creation: a Prefix (short,
/// non-secret, stored in plain text and indexed for fast lookup) and a
/// Secret (the actual credential, never stored — only its hash is kept).
/// This split exists because Argon2id's hash cannot be looked up by
/// value the way a plain string could, so the Prefix lets verification
/// find the right record before hashing/comparing the Secret.
/// </para>
/// </summary>
public class ApiKey : Entity<Guid>
{
    /// <summary>
    /// The public, non-secret prefix of the key, stored in plain text
    /// and indexed for fast lookup. Identifies which record to verify
    /// against without revealing the secret itself.
    /// </summary>
    public string Prefix { get; set; } = string.Empty;

    /// <summary>
    /// The Argon2id hash of the secret portion of the key. The original
    /// secret value is never stored anywhere and cannot be recovered —
    /// if lost, a new key must be created.
    /// </summary>
    [SensitiveData]
    public string SecretHash { get; set; } = string.Empty;

    /// <summary>
    /// A human-readable label identifying who/what this key belongs to
    /// (e.g. "Partner XYZ Integration", "Nightly Batch Job"), useful for
    /// auditing and revoking the right key when needed.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The identifier of the user who created this key, useful for
    /// auditing who is responsible for a given integration's access.
    /// </summary>
    public Guid CreatedById { get; set; }

    /// <summary>
    /// Whether this key is currently active. Set to false to revoke a
    /// key without deleting its history (e.g. for audit purposes).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// The UTC time this key expires and can no longer be used. Null
    /// means the key never expires automatically.
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// The UTC time this key was last successfully used, useful for
    /// identifying stale/unused keys that could be revoked.
    /// </summary>
    public DateTime? LastUsedAt { get; set; }
}