namespace TestAPI.Business.Features.BlackListIps.Commands.Create;

public class CreateBlackListIpResponse
{
    // The IP address that was added to the blacklist.
    public string IpAddress { get; set; } = string.Empty;

    // The reason provided for blacklisting this IP address.
    public string? Reason { get; set; }

    // The UTC datetime when this blacklist entry will automatically expire. Null means it never expires.
    public DateTime? ExpiresAt { get; set; }

    // Indicates whether this blacklist entry is currently active.
    public bool IsActive { get; set; } = true;

    // Indicates whether this entry was created automatically by the system rather than manually by an admin.
    public bool IsAutomatic { get; set; } = false;
}