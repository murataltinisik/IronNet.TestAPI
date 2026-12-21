namespace TestAPI.Business.Features.Roles.Queries.GetLookup;

public class GetLookupRoleQueryItemDto
{
    // The unique identifier of the role.
    public Guid Id { get; set; }

    // The unique key identifier of the role (e.g. "SUPER_ADMIN").
    public string Key { get; set; } = string.Empty;

    // A human-readable description of what this role grants access to.
    public string Description { get; set; } = string.Empty;
}