using IronNet.Core.Entity;

namespace TestAPI.Entity;

public class Permission : Entity<Guid>
{
    // A short, unique identifier for the permission used in authorization checks (e.g. "Users.Create").
    public string Key { get; set; } = string.Empty;

    // A human-readable explanation of what this permission grants access to.
    public string Description { get; set; } = string.Empty;
}