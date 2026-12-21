namespace TestAPI.Business.Features.Users.Commands.Update;

public class UpdateUserResponse
{
    // The unique identifier of the updated user.
    public Guid Id { get; set; }

    // The updated first name of the user.
    public string FirstName { get; set; } = string.Empty;

    // The updated last name of the user.
    public string LastName { get; set; } = string.Empty;

    // The updated username of the user.
    public string Username { get; set; } = string.Empty;

    // The email address of the updated user.
    public string Email { get; set; } = string.Empty;

    // The UTC datetime when this record was last updated.
    public DateTime UpdatedAt { get; set; }
}