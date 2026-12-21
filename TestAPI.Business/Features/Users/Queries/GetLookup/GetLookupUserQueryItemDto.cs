namespace TestAPI.Business.Features.Users.Queries.GetLookup;

public class GetLookupUserQueryItemDto
{
    // The unique identifier of the user.
    public Guid Id { get; set; }

    // The full name of the user, used for display in select boxes.
    public string FullName { get; set; } = string.Empty;

    // The email address of the user.
    public string Email { get; set; } = string.Empty;
}