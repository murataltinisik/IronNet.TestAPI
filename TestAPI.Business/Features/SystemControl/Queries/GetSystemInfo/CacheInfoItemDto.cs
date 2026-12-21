namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class CacheInfoItemDto
{
    // Whether the application can currently reach the cache server.
    public bool IsConnected { get; set; }

    // Round-trip time for a lightweight cache ping, in milliseconds.
    public long PingMs { get; set; }
}