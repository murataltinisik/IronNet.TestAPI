namespace TestAPI.Business.Features.Roles.Commands.Create;

public class CreateRoleResponse
{
    // The unique identifier of the newly created role.
    public Guid Id { get; set; }

    // The unique key identifier of the newly created role.
    public string Key { get; set; } = string.Empty;

    // The description of the newly created role.
    public string Description { get; set; } = string.Empty;

    // The UTC datetime when this role was created.
    public DateTime CreatedAt { get; set; }
}