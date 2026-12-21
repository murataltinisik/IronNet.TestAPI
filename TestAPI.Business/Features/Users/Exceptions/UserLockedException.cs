using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class UserLockedException : SafeException
{
    public UserLockedException(string message) : base(message)
    {
    }
}