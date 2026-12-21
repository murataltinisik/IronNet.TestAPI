using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using IronNet.Core.Interfaces;
using MediatR;
using Microsoft.Extensions.Hosting;

namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class GetSystemInfoHandler : IRequestHandler<GetSystemInfoQuery, GetSystemInfoResponse>
{
    private readonly ICacheService _cacheService;
    private readonly IHostEnvironment _hostEnvironment;
    private readonly IDbConnectionChecker _dbConnectionChecker;

    public GetSystemInfoHandler(
        ICacheService cacheService,
        IHostEnvironment hostEnvironment,
        IDbConnectionChecker dbConnectionChecker)
    {
        _cacheService = cacheService;
        _hostEnvironment = hostEnvironment;
        _dbConnectionChecker = dbConnectionChecker;
    }

    public async Task<GetSystemInfoResponse> Handle(GetSystemInfoQuery request, CancellationToken cancellationToken)
    {
        var process = Process.GetCurrentProcess();

        // --- Database ping ---
        var dbStopwatch = Stopwatch.StartNew();
        bool dbConnected = await _dbConnectionChecker.CheckAsync(cancellationToken);
        dbStopwatch.Stop();

        // --- Cache ping ---
        var cacheStopwatch = Stopwatch.StartNew();
        bool cacheConnected = await _cacheService.IsConnectedAsync(cancellationToken);
        cacheStopwatch.Stop();

        // --- Uptime ---
        TimeSpan uptime = DateTime.UtcNow - process.StartTime.ToUniversalTime();
        string uptimeFormatted = $"{(int)uptime.TotalDays}d {uptime.Hours}h {uptime.Minutes}m {uptime.Seconds}s";

        return new GetSystemInfoResponse
        {
            Application = new ApplicationInfoItemDto
            {
                Name = _hostEnvironment.ApplicationName,
                Version = Assembly.GetEntryAssembly()
                    ?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                    ?.InformationalVersion ?? "unknown",
                Environment = _hostEnvironment.EnvironmentName,
            },
            Server = new ServerInfoItemDto
            {
                HostName = System.Net.Dns.GetHostName(),
                OperatingSystem = RuntimeInformation.OSDescription,
                CpuCoreCount = Environment.ProcessorCount,
                TotalMemoryMb = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024 / 1024,
                UsedMemoryMb = process.WorkingSet64 / 1024 / 1024,
            },
            Runtime = new RuntimeInfoItemDto
            {
                DotNetVersion = RuntimeInformation.FrameworkDescription,
                Uptime = uptimeFormatted,
                ProcessId = process.Id,
            },
            Time = new TimeInfoItemDto
            {
                UtcNow = DateTime.UtcNow,
                TimeZone = TimeZoneInfo.Local.Id,
            },
            Database = new DatabaseInfoItemDto
            {
                IsConnected = dbConnected,
                PingMs = dbStopwatch.ElapsedMilliseconds,
            },
            Cache = new CacheInfoItemDto
            {
                IsConnected = cacheConnected,
                PingMs = cacheStopwatch.ElapsedMilliseconds,
            }
        };
    }
}