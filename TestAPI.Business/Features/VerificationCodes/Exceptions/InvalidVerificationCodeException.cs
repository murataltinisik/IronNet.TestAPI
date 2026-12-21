using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.VerificationCodes.Exceptions;

public class InvalidVerificationCodeException : SafeException
{
    public InvalidVerificationCodeException(string message) : base(message)
    {
    }
}