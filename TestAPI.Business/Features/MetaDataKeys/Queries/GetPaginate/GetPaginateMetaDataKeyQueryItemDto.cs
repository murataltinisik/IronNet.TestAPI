namespace TestAPI.Business.Features.MetaDataKeys.Queries.GetPaginate;

/// <summary>
/// Represents a single metadata key row in the paginated response.
/// </summary>
public class GetPaginateMetaDataKeyQueryItemDto
{
    /// <summary>The unique identifier of the metadata key.</summary>
    public Guid Id { get; set; }

    /// <summary>The key identifier.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The human-readable description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>The date and time the key was created.</summary>
    public DateTime CreatedAt { get; set; }
}