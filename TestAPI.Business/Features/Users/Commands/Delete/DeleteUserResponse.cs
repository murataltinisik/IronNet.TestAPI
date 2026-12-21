namespace TestAPI.Business.Features.Users.Commands.Delete;

public class DeleteUserResponse
{
    // The unique identifier of the deleted user.
    public Guid Id { get; set; }

    // The email address of the deleted user.
    public string Email { get; set; } = string.Empty;
}