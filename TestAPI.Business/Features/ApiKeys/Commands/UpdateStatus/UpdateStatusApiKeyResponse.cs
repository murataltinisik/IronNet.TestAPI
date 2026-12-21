namespace TestAPI.Business.Features.ApiKeys.Commands.UpdateStatus;

public class UpdateStatusApiKeyResponse
{
    // The unique identifier of the updated API key record.
    public Guid Id { get; set; }

    // The new active/inactive status of the API key.
    public bool IsActive { get; set; }
}