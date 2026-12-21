using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Users.Commands.VerifyEmail;

[AuditLog(action: ActionLogType.EmailVerify)]
[CacheRemove("Users", true)]
public class VerifyEmailCommand : ICommand<VerifyEmailResponse>
{
    [SensitiveData]
    public string Code { get; set; } = string.Empty;
}