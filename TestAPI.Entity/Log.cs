using IronNet.Core.Attributes;
using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Represents a structured log entry written by Serilog's MSSqlServer sink.
/// This entity is read-only from the application's perspective —
/// records are inserted exclusively by Serilog, never by EF.
/// </summary>
public class Log : Entity<int>
{
    /// <summary>The rendered log message.</summary>
    public string? Message { get; set; }

    /// <summary>The log severity level stored as an integer (0=Verbose … 5=Fatal).</summary>
    public byte Level { get; set; }

    /// <summary>The full exception string, if an exception was attached to this log entry.</summary>
    public string? Exception { get; set; }


    /// <summary>The ID of the authenticated user who triggered the request, if available.</summary>
    [DataSubject]
    public Guid? UserId { get; set; }

    /// <summary>The client's IP address (supports both IPv4 and IPv6, max 45 chars).</summary>
    [PersonalData]
    public string? IpAddress { get; set; }

    /// <summary>The HTTP path of the request that produced this log entry.</summary>
    public string? RequestPath { get; set; }

    /// <summary>The User-Agent header sent by the client.</summary>
    [PersonalData]
    public string? UserAgent { get; set; }

    /// <summary>The HTTP method of the request (GET, POST, PUT, DELETE, etc.).</summary>
    public string? RequestMethod { get; set; }

    /// <summary>The HTTP status code returned to the client.</summary>
    public int? ResponseStatusCode { get; set; }

    /// <summary>How long the request took to complete, in milliseconds.</summary>
    public int? ExecutionTimeMs { get; set; }

    /// <summary>The hosting environment name (Development, Staging, Production, etc.).</summary>
    public string? Environment { get; set; }

    /// <summary>The correlation ID that ties all log entries for a single request together.</summary>
    public Guid? CorrelationId { get; set; }
}