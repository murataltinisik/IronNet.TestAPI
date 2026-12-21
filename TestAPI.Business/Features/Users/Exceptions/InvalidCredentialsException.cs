using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class InvalidCredentialsException : SafeException
{
    public InvalidCredentialsException(string message) : base(message)
    {
    }
}