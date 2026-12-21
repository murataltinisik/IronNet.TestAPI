namespace TestAPI.Business.Features.Permissions.Commands.Delete;

public class DeletePermissionResponse
{
    // The unique identifier of the deleted Permission.
    public Guid Id { get; set; }

    // The key of the deleted permission.
    public string Key { get; set; } = string.Empty;
}