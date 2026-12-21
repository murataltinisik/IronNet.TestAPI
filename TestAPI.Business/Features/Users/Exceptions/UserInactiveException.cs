using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class UserInactiveException : SafeException
{
    public UserInactiveException(string message) : base(message)
    {
    }
}