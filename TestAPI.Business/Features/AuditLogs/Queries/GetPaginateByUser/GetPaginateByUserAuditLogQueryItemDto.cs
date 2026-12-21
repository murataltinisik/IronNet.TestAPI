namespace TestAPI.Business.Features.AuditLogs.Queries.GetPaginateByUser;

/// <summary>
/// Represents a single audit log entry returned within a paginated list.
/// </summary>
public class GetPaginateByUserAuditLogQueryItemDto
{
    /// <summary>The unique identifier of the audit log entry.</summary>
    public Guid Id { get; set; }

    /// <summary>The identifier of the user who performed the action, if authenticated.</summary>
    public Guid? UserId { get; set; }

    /// <summary>The name of the affected entity/table (e.g. "Category").</summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>The identifier of the affected record.</summary>
    public string EntityId { get; set; } = string.Empty;

    /// <summary>The type of action performed (e.g. "Created", "Updated", "Deleted").</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>The full name of the command that triggered this change.</summary>
    public string CommandName { get; set; } = string.Empty;

    /// <summary>The entity's state before the change, as JSON. Null for creation.</summary>
    public string? OldData { get; set; }

    /// <summary>The entity's state after the change, as JSON. Null for deletion.</summary>
    public string? NewData { get; set; }

    /// <summary>The IP address the request originated from.</summary>
    public string? IpAddress { get; set; }

    /// <summary>The UTC timestamp when the audit entry was recorded.</summary>
    public DateTime CreatedAt { get; set; }
}