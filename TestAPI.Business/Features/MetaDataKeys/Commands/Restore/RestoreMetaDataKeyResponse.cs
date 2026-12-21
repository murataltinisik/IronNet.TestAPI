namespace TestAPI.Business.Features.MetaDataKeys.Commands.Restore;

/// <summary>
/// Returned after a metadata key is successfully restored.
/// </summary>
public class RestoreMetaDataKeyResponse
{
    /// <summary>The unique identifier of the restored metadata key.</summary>
    public Guid Id { get; set; }

    /// <summary>The restored key identifier.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The restored description.</summary>
    public string Description { get; set; } = string.Empty;
}