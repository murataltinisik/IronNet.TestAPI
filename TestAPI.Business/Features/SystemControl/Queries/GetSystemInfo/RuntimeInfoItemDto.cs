namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class RuntimeInfoItemDto
{
    // The .NET runtime version the process is running on.
    public string DotNetVersion { get; set; } = string.Empty;

    // How long the process has been running since it started.
    public string Uptime { get; set; } = string.Empty;

    // The OS-level process identifier for this application instance.
    public int ProcessId { get; set; }
}