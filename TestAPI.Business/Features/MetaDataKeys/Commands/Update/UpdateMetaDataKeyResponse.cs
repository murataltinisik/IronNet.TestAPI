namespace TestAPI.Business.Features.MetaDataKeys.Commands.Update;

/// <summary>
/// Returned after a metadata key is successfully updated.
/// </summary>
public class UpdateMetaDataKeyResponse
{
    /// <summary>The unique identifier of the updated metadata key.</summary>
    public Guid Id { get; set; }

    /// <summary>The updated key identifier.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The updated description.</summary>
    public string Description { get; set; } = string.Empty;
}