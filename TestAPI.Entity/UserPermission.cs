using IronNet.Core.Entity;

namespace TestAPI.Entity;

public class UserPermission : Entity<Guid>
{
    // The ID of the user this permission assignment belongs to.
    public Guid UserId { get; set; }

    // The ID of the permission assigned to the user.
    public Guid PermissionId { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}