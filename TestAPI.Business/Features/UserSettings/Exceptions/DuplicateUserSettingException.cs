using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserSettings.Exceptions;

public class DuplicateUserSettingException : SafeException
{
    public DuplicateUserSettingException(string message) : base(message)
    {
    }
}