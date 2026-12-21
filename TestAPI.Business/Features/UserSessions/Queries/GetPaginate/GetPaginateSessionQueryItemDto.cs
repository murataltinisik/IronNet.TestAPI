namespace TestAPI.Business.Features.UserSessions.Queries.GetPaginate;

public class GetPaginateSessionQueryItemDto
{
    // User
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Session status
    public bool IsActive { get; set; }
    public bool IsLocked { get; set; }

    // Login details
    public Guid LoginHistoryId { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? DeviceType { get; set; }
    public string? Browser { get; set; }
    public string? OperatingSystem { get; set; }
    public DateTime LoginAt { get; set; }
}