using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.ConfirmEmailChange;

[AuditLog(action: ActionLogType.Update)]
[CacheRemove("Users", true)]
public class ConfirmEmailChangeCommand : ICommand<ConfirmEmailChangeResponse>
{
    // The new email address to apply after verification.
    public string NewEmail { get; set; } = string.Empty;

    // The verification code sent to the new email address.
    public string Code { get; set; } = string.Empty;
}