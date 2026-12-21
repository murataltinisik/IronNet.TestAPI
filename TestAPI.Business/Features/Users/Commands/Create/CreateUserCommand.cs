using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.Create;

[AuditLog(action: ActionLogType.Create)]
[CacheRemove("Users", true)]
[RequireRole("SUPER_ADMIN", "SYSTEM_MANAGER")]
[RequirePermission("Users.Create")]
public class CreateUserCommand : ICommand<CreateUserResponse>
{
    // The first name of the user to be created.
    public string FirstName { get; set; } = string.Empty;

    // The last name of the user to be created.
    public string LastName { get; set; } = string.Empty;

    // The email address of the user to be created.
    public string Email { get; set; } = string.Empty;

    // The username of the user to be created.
    public string Username { get; set; } = string.Empty;

    // The plain-text password of the user. Will be hashed before storage.
    public string Password { get; set; } = string.Empty;
}