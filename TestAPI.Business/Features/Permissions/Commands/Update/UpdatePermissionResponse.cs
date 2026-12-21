namespace TestAPI.Business.Features.Permissions.Commands.Update;

public class UpdatePermissionResponse
{
    // The unique identifier of the updated Permission.
    public Guid Id { get; set; }

    // The updated key of the Permission.
    public string Key { get; set; } = string.Empty;

    // The updated description of the Permission.
    public string Description { get; set; } = string.Empty;

    // The UTC datetime when this Permission was last updated.
    public DateTime UpdatedAt { get; set; }
}