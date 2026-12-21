using System.Windows.Input;
using IronNet.Core.Attributes;
using IronNet.Core.Audit;
using IronNet.Core.Interfaces;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.UserSettings.Commands.Create;

[AuditLog(action: ActionLogType.Create)]
[CacheRemove("UserSettings", true)]
public class CreateUserSettingCommand : ICommand<CreateUserSettingResponse>
{
    /// <summary>The setting key that identifies what preference is being stored.</summary>
    public UserSettingKeyType Key { get; set; }

    /// <summary>The setting value, stored as a plain string or serialized JSON.</summary>
    public string Value { get; set; } = string.Empty;
}