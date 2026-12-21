namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class TimeInfoItemDto
{
    // Current date and time on the server, expressed in UTC.
    public DateTime UtcNow { get; set; }

    // The IANA time zone identifier the server is configured to use.
    public string TimeZone { get; set; } = string.Empty;
}