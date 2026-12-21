using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.LoginHistories.Queries.GetPaginate;

public class GetPaginateLoginHistoryQueryItemDto
{
    // Unique record identifier.
    public Guid Id { get; set; }

    // The value the user typed in — email or username.
    public string Identifier { get; set; } = string.Empty;

    // Whether the attempt succeeded or why it failed.
    public LoginStatusType Status { get; set; }

    // Client IP at the time of the attempt.
    public string? IpAddress { get; set; }

    // Raw User-Agent header sent by the client.
    public string? UserAgent { get; set; }

    // Device type parsed from the User-Agent (e.g. Desktop, Mobile, Tablet).
    public string? DeviceType { get; set; }

    // Browser name parsed from the User-Agent (e.g. Chrome, Safari).
    public string? Browser { get; set; }

    // Operating system parsed from the User-Agent (e.g. Windows, macOS, Android).
    public string? OperatingSystem { get; set; }

    // When the login attempt happened.
    public DateTime CreatedAt { get; set; }
}