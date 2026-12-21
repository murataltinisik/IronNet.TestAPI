namespace TestAPI.Business.Features.Roles.Commands.Update;

public class UpdateRoleResponse
{
    // The unique identifier of the updated role.
    public Guid Id { get; set; }

    // The updated key of the role.
    public string Key { get; set; } = string.Empty;

    // The updated description of the role.
    public string Description { get; set; } = string.Empty;

    // The UTC datetime when this role was last updated.
    public DateTime UpdatedAt { get; set; }
}