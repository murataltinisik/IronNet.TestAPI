using IronNet.Core.Attributes;
using IronNet.Core.Entity;

namespace TestAPI.Entity;

/// <summary>
/// Records a single change made to a piece of data — who made it, when,
/// to which entity, and what the data looked like before and after.
/// </summary>
public class AuditLog : Entity<Guid>
{
    /// <summary>The identifier of the user who performed the action, if authenticated.</summary>
    [DataSubject]
    public Guid? UserId { get; set; }

    /// <summary>The name of the affected entity/table (e.g. "Category").</summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>The identifier of the affected record.</summary>
    public string EntityId { get; set; } = string.Empty;

    /// <summary>The type of action performed (e.g. "Created", "Updated", "Deleted").</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>The full name of the command that triggered this change (e.g. "CreateCategoryCommand").</summary>
    public string CommandName { get; set; } = string.Empty;

    /// <summary>The entity's state before the change, as JSON. Null for creation.</summary>
    public string? OldData { get; set; }

    /// <summary>The entity's state after the change, as JSON. Null for deletion.</summary>
    public string? NewData { get; set; }

    /// <summary>The IP address the request originated from, if determinable.</summary>
    [PersonalData]
    public string? IpAddress { get; set; }
    
    // Navigation Properties
    public User? User { get; set; }
}