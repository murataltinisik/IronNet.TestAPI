namespace TestAPI.Business.Features.MetaDataKeys.Commands.Create;

/// <summary>
/// Returned after a metadata key is successfully created.
/// </summary>
public class CreateMetaDataKeyResponse
{
    /// <summary>The unique identifier of the newly created metadata key.</summary>
    public Guid Id { get; set; }

    /// <summary>The key identifier.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The description of the metadata key.</summary>
    public string Description { get; set; } = string.Empty;
}