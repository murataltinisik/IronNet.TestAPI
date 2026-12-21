namespace TestAPI.Business.Features.Permissions.Commands.Create;

public class CreatePermissionResponse
{
    // The unique identifier of the newly created Permission.
    public Guid Id { get; set; }

    // The unique key identifier of the newly created Permission.
    public string Key { get; set; } = string.Empty;

    // The description of the newly created Permission.
    public string Description { get; set; } = string.Empty;

    // The UTC datetime when this Permission was created.
    public DateTime CreatedAt { get; set; }
}