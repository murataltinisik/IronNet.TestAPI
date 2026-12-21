namespace TestAPI.Business.Features.ApiKeys.Queries.GetPaginate;

public class GetPaginateApiKeyQueryItemDto
{
    // The unique identifier of the API key record.
    public Guid Id { get; set; }

    // A human-readable label identifying who or what this key belongs to.
    public string Name { get; set; } = string.Empty;

    // The identifier of the user who created this API key.
    public Guid CreatedById { get; set; }

    // Indicates whether this API key is currently active.
    public bool IsActive { get; set; }

    // The UTC datetime when this API key will expire. Null means it never expires.
    public DateTime? ExpiresAt { get; set; }

    // The UTC datetime when this API key was last successfully used.
    public DateTime? LastUsedAt { get; set; }

    // The UTC datetime when this record was created.
    public DateTime CreatedAt { get; set; }

    // The UTC datetime when this record was last updated.
    public DateTime UpdatedAt { get; set; }
}