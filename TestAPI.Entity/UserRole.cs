using IronNet.Core.Entity;

namespace TestAPI.Entity;

public class UserRole : Entity<Guid>
{
    // The ID of the user this role assignment belongs to.
    public Guid UserId { get; set; }

    // The ID of the role assigned to the user.
    public Guid RoleId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}