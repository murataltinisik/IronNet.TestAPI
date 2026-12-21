namespace TestAPI.Business.Features.Roles.Queries.GetPaginate;

public class GetPaginateRoleQueryItemDto
{
    // The unique identifier of the role.
    public Guid Id { get; set; }

    // The unique key identifier of the role (e.g. "SUPER_ADMIN").
    public string Key { get; set; } = string.Empty;

    // A human-readable description of what this role grants access to.
    public string Description { get; set; } = string.Empty;

    // The UTC datetime when this role was created.
    public DateTime CreatedAt { get; set; }

    // The UTC datetime when this role was last updated.
    public DateTime UpdatedAt { get; set; }
}