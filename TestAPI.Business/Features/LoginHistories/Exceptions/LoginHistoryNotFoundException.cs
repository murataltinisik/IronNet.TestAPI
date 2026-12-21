using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.LoginHistories.Exceptions;

public class LoginHistoryNotFoundException : SafeException
{
    public LoginHistoryNotFoundException(string message) : base(message)
    {
    }
}