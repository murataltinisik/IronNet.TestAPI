namespace TestAPI.Business.Features.Users.Commands.Create;

public class CreateUserResponse
{
    // The unique identifier of the newly created user.
    public Guid Id { get; set; }

    // The first name of the newly created user.
    public string FirstName { get; set; } = string.Empty;

    // The last name of the newly created user.
    public string LastName { get; set; } = string.Empty;

    // The email address of the newly created user.
    public string Email { get; set; } = string.Empty;

    // The username of the newly created user.
    public string Username { get; set; } = string.Empty;

    // The UTC datetime when this user record was created.
    public DateTime CreatedAt { get; set; }
}