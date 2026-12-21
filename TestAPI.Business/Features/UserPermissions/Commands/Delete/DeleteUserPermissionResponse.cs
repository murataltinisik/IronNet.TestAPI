namespace TestAPI.Business.Features.UserPermissions.Commands.Delete;

public class DeleteUserPermissionResponse
{
    // The unique identifier of the deleted user Permission assignment.
    public Guid Id { get; set; }

    // The ID of the user the Permission was removed from.
    public Guid UserId { get; set; }

    // The ID of the Permission that was removed.
    public Guid PermissionId { get; set; }
}