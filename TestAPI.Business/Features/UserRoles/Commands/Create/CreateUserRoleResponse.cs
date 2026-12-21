namespace TestAPI.Business.Features.UserRoles.Commands.Create;

public class CreateUserRoleResponse
{
    // The unique identifier of the newly created user role assignment.
    public Guid Id { get; set; }

    // The ID of the user the role was assigned to.
    public Guid UserId { get; set; }

    // The ID of the role that was assigned.
    public Guid RoleId { get; set; }

    // The UTC datetime when this assignment was created.
    public DateTime CreatedAt { get; set; }
}