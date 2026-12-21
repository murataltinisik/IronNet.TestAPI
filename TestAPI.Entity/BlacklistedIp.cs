using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Represents a blocked IP address, preventing all requests originating
/// from it from reaching the application. Checked by IpBlacklistMiddleware
/// on every incoming request, before any further processing occurs.
/// </summary>
public class BlacklistedIp : Entity<Guid>
{
    /// <summary>The blocked IP address (IPv4 or IPv6).</summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// A short explanation of why this IP was blocked (e.g. "Repeated
    /// failed login attempts", "Manually blocked by admin"), useful for
    /// auditing/reviewing blocklist entries later.
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// The UTC time this block expires and the IP becomes usable again.
    /// Null means the block is permanent, with no automatic expiration.
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Whether this entry currently represents an active block. Set to
    /// false to lift a block without deleting its history (e.g. for
    /// audit purposes), as an alternative to relying solely on
    /// <see cref="ExpiresAt"/>.
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Whether this entry was created automatically by a system process
    /// (e.g. HoneypotMiddleware detecting a bot/scanner hitting a trap
    /// path) rather than manually by an administrator. Defaults to
    /// false, since most existing entries are manual admin decisions;
    /// automated detectors explicitly set this to true when inserting.
    /// </summary>
    public bool IsAutomatic { get; set; } = false;
}