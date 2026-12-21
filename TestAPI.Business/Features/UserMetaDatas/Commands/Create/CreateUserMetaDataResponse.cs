namespace TestAPI.Business.Features.UserMetaDatas.Commands.Create;

/// <summary>
/// Returned after a user metadata entry is successfully created.
/// </summary>
public class CreateUserMetaDataResponse
{
    /// <summary>The unique identifier of the newly created metadata entry.</summary>
    public Guid Id { get; set; }

    /// <summary>The id of the user this metadata belongs to.</summary>
    public Guid UserId { get; set; }

    /// <summary>The id of the metadata key.</summary>
    public Guid MetaDataKeyId { get; set; }

    /// <summary>The stored metadata value.</summary>
    public string Value { get; set; } = string.Empty;
}