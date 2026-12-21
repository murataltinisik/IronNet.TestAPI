using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class DuplicateUserException : SafeException
{
    public DuplicateUserException(string message) : base(message)
    {
    }
}