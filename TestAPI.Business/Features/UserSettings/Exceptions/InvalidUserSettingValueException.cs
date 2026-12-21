using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserSettings.Exceptions;

public class InvalidUserSettingValueException : SafeException
{
    public InvalidUserSettingValueException(string message) : base(message)
    {
    }
}