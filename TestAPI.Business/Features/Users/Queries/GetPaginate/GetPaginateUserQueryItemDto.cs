namespace TestAPI.Business.Features.Users.Queries.GetPaginate;

public class GetPaginateUserQueryItemDto
{
    // The unique identifier of the user.
    public Guid Id { get; set; }

    // The first name of the user.
    public string FirstName { get; set; } = string.Empty;

    // The last name of the user.
    public string LastName { get; set; } = string.Empty;

    // The email address of the user.
    public string Email { get; set; } = string.Empty;

    // The username of the user.
    public string Username { get; set; } = string.Empty;

    // Indicates whether the user's email address has been confirmed.
    public bool EmailConfirmed { get; set; }

    // Indicates whether the user account is currently active.
    public bool IsActive { get; set; }

    // Indicates whether the user account is currently locked.
    public bool IsLocked { get; set; }

    // The UTC datetime when this user record was created.
    public DateTime CreatedAt { get; set; }

    // The UTC datetime when this user record was last updated.
    public DateTime UpdatedAt { get; set; }
}