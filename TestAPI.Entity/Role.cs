using IronNet.Core.Entity;

namespace TestAPI.Entity;

public class Role : Entity<Guid>
{
    // A short, unique identifier for the role used in authorization checks (e.g. "SUPER_ADMIN").
    public string Key { get; set; } = string.Empty;

    // A human-readable explanation of what this role grants access to.
    public string Description { get; set; } = string.Empty;
}