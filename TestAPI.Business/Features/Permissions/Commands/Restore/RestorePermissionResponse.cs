namespace TestAPI.Business.Features.Permissions.Commands.Restore;

public class RestorePermissionResponse
{
    // The unique identifier of the restored Permission.
    public Guid Id { get; set; }

    // The key of the restored Permission.
    public string Key { get; set; } = string.Empty;
}