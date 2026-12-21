using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.UpdatePassword;

[AuditLog(action: ActionLogType.PasswordChange)]
[CacheRemove("Users", true)]
[RequireRole("SUPER_ADMIN")]
[RequirePermission("Users.UpdatePassword")]
public class UpdatePasswordUserCommand : ICommand<UpdatePasswordUserResponse>
{
    // The unique identifier of the user whose password will be updated.
    public Guid Id { get; set; }

    [SensitiveData]
    // The new plain-text password. Will be hashed before storage.
    public string NewPassword { get; set; } = string.Empty;

    [SensitiveData]
    // Confirmation of the new password to prevent typos.
    public string NewPasswordConfirm { get; set; } = string.Empty;
}