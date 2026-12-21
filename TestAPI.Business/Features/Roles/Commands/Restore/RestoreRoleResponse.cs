namespace TestAPI.Business.Features.Roles.Commands.Restore;

public class RestoreRoleResponse
{
    // The unique identifier of the restored role.
    public Guid Id { get; set; }

    // The key of the restored role.
    public string Key { get; set; } = string.Empty;
}