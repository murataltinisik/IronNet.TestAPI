namespace TestAPI.Business.Features.MetaDataKeys.Queries.GetLookup;

/// <summary>
/// Represents a single metadata key item in the lookup response.
/// </summary>
public class GetLookupMetaDataKeyQueryItemDto
{
    /// <summary>The unique identifier of the metadata key.</summary>
    public Guid Id { get; set; }

    /// <summary>The key identifier.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The human-readable description.</summary>
    public string Description { get; set; } = string.Empty;
}