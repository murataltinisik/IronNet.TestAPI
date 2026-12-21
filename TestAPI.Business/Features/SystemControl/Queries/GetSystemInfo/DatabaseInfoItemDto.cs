namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class DatabaseInfoItemDto
{
    // Whether the application can currently reach the database.
    public bool IsConnected { get; set; }

    // Round-trip time for a lightweight database ping, in milliseconds.
    public long PingMs { get; set; }
}