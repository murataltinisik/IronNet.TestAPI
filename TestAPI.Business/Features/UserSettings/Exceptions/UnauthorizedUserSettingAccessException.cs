using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserSettings.Exceptions;

public class UnauthorizedUserSettingAccessException : SafeException
{
    public UnauthorizedUserSettingAccessException(string message) : base(message)
    {
    }
}