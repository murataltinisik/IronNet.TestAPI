namespace TestAPI.Business.Features.Permissions.Queries.GetLookup;

public class GetLookupPermissionQueryItemDto
{
    // The unique identifier of the Permission.
    public Guid Id { get; set; }

    // The unique key identifier of the Permission (e.g. "SUPER_ADMIN").
    public string Key { get; set; } = string.Empty;

    // A human-readable description of what this Permission grants access to.
    public string Description { get; set; } = string.Empty;
}