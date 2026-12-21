namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class ServerInfoItemDto
{
    // The network hostname of the machine running this process.
    public string HostName { get; set; } = string.Empty;

    // The operating system description reported by the runtime.
    public string OperatingSystem { get; set; } = string.Empty;

    // Number of logical CPU cores available to this process.
    public int CpuCoreCount { get; set; }

    // Total physical memory installed on the machine, in megabytes.
    public long TotalMemoryMb { get; set; }

    // Memory currently in use by this process, in megabytes.
    public long UsedMemoryMb { get; set; }
}