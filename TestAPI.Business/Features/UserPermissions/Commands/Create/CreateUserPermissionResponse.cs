namespace TestAPI.Business.Features.UserPermissions.Commands.Create;

public class CreateUserPermissionResponse
{
    // The unique identifier of the newly created user Permission assignment.
    public Guid Id { get; set; }

    // The ID of the user the Permission was assigned to.
    public Guid UserId { get; set; }

    // The ID of the Permission that was assigned.
    public Guid PermissionId { get; set; }

    // The UTC datetime when this assignment was created.
    public DateTime CreatedAt { get; set; }
}