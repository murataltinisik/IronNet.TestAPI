namespace TestAPI.Business.Features.MetaDataKeys.Commands.Delete;

/// <summary>
/// Returned after a metadata key is successfully soft-deleted.
/// </summary>
public class DeleteMetaDataKeyResponse
{
    /// <summary>The unique identifier of the deleted metadata key.</summary>
    public Guid Id { get; set; }
}