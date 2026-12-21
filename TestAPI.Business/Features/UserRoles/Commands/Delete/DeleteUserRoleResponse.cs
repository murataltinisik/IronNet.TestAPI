namespace TestAPI.Business.Features.UserRoles.Commands.Delete;

public class DeleteUserRoleResponse
{
    // The unique identifier of the deleted user role assignment.
    public Guid Id { get; set; }

    // The ID of the user the role was removed from.
    public Guid UserId { get; set; }

    // The ID of the role that was removed.
    public Guid RoleId { get; set; }
}