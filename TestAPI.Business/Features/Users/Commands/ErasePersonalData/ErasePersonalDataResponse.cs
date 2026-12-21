namespace TestAPI.Business.Features.Users.Commands.ErasePersonalData;

public class ErasePersonalDataResponse
{
    // The unique identifier of the erased user.
    public Guid Id { get; set; }

    // Rows anonymized per entity (User, LoginHistory…).
    public Dictionary<string, int> Anonymized { get; set; } = [];

    // Rows deleted per entity (entities marked [EraseByDeleting], such as verification codes).
    public Dictionary<string, int> Deleted { get; set; } = [];
}
