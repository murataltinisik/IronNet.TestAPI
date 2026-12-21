namespace TestAPI.Business.Features.UserMetaDatas.Queries.GetPaginateByUser;

/// <summary>
/// Represents a single user metadata row in the paginated response.
/// </summary>
public class GetPaginateUserMetaDataByUserQueryItemDto
{
    /// <summary>The unique identifier of the metadata entry.</summary>
    public Guid Id { get; set; }

    /// <summary>The id of the metadata key.</summary>
    public Guid MetaDataKeyId { get; set; }

    /// <summary>The metadata key identifier string.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The stored metadata value.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>The date and time the entry was created.</summary>
    public DateTime CreatedAt { get; set; }
}