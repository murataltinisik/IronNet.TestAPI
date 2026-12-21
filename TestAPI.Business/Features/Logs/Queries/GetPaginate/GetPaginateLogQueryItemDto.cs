using TestAPI.Entity;

namespace TestAPI.Business.Features.Logs.Queries.GetPaginate;

/// <summary>
/// Represents a single log entry returned within a paginated list.
/// </summary>
public class GetPaginateLogQueryItemDto
{
    /// <summary>The unique identifier of the log entry.</summary>
    public int Id { get; set; }

    /// <summary>The rendered log message.</summary>
    public string? Message { get; set; }

    /// <summary>The log severity level as an integer.</summary>
    public byte Level { get; set; }

    /// <summary>The full exception string, if present.</summary>
    public string? Exception { get; set; }

    /// <summary>The UTC timestamp when the log entry was written.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>The ID of the authenticated user who triggered the request.</summary>
    public Guid? UserId { get; set; }

    /// <summary>The client's IP address.</summary>
    public string? IpAddress { get; set; }

    /// <summary>The HTTP path of the request.</summary>
    public string? RequestPath { get; set; }

    /// <summary>The HTTP method of the request.</summary>
    public string? RequestMethod { get; set; }

    /// <summary>The HTTP status code returned to the client.</summary>
    public int? ResponseStatusCode { get; set; }

    /// <summary>How long the request took to complete, in milliseconds.</summary>
    public int? ExecutionTimeMs { get; set; }

    /// <summary>The hosting environment name.</summary>
    public string? Environment { get; set; }

    /// <summary>The correlation ID that ties all log entries for a single request together.</summary>
    public Guid? CorrelationId { get; set; }
}