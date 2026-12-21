using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserSettings.Exceptions;

public class UserSettingNotFoundException : SafeException
{
    public UserSettingNotFoundException(string message) : base(message)
    {
    }
}