namespace TestAPI.Business.Features.UserMetaDatas.Commands.Delete;

/// <summary>
/// Returned after a user metadata entry is successfully soft-deleted.
/// </summary>
public class DeleteUserMetaDataResponse
{
    /// <summary>The unique identifier of the deleted metadata entry.</summary>
    public Guid Id { get; set; }
}