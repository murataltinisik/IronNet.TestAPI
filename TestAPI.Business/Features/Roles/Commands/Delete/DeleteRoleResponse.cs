namespace TestAPI.Business.Features.Roles.Commands.Delete;

public class DeleteRoleResponse
{
    // The unique identifier of the deleted role.
    public Guid Id { get; set; }

    // The key of the deleted role.
    public string Key { get; set; } = string.Empty;
}