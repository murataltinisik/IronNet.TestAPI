namespace TestAPI.Business.Features.BlackListIps.Queries.GetPaginate;

public class GetPaginateBlackListIpQueryItemDto
{
    // The unique identifier of the blacklisted IP record.
    public Guid Id { get; set; }

    // The blacklisted IP address.
    public string IpAddress { get; set; } = string.Empty;

    // The reason provided for blacklisting this IP address.
    public string? Reason { get; set; }

    // The UTC datetime when this blacklist entry will automatically expire. Null means it never expires.
    public DateTime? ExpiresAt { get; set; }

    // Indicates whether this blacklist entry is currently active.
    public bool IsActive { get; set; }

    // Indicates whether this entry was created automatically by the system.
    public bool IsAutomatic { get; set; }

    // The UTC datetime when this record was created.
    public DateTime CreatedAt { get; set; }

    // The UTC datetime when this record was last updated.
    public DateTime UpdatedAt { get; set; }
}