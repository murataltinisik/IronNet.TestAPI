using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class UserNotFoundException : SafeException
{
    public UserNotFoundException(string message) : base(message) {}
}