using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class UserNotDeletedException : SafeException
{
    public UserNotDeletedException(string message) : base(message)
    {
    }
}