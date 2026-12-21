using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Users.Exceptions;

public class UserEmailNotConfirmedException : SafeException
{
    public UserEmailNotConfirmedException(string message) : base(message)
    {
    }
}