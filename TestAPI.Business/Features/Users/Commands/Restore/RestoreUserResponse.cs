namespace TestAPI.Business.Features.Users.Commands.Restore;

public class RestoreUserResponse
{
    // The unique identifier of the restored user.
    public Guid Id { get; set; }

    // The email address of the restored user.
    public string Email { get; set; } = string.Empty;
}