using System.Windows.Input;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.UserSettings.Commands.Delete;

[AuditLog(action: ActionLogType.Delete)]
[CacheRemove("UserSettings", true)]
public class DeleteUserSettingCommand : ICommand<DeleteUserSettingResponse>
{
    public Guid Id { get; set; }
}