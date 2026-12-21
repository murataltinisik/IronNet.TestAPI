using IronNet.Core.Audit;
using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Auth.Commands.Logout;

[AuditLog(action: ActionLogType.Logout)]
[CacheRemove("LoginHistories", true)]
public class LogoutCommand : ICommand<LogoutResponse>;