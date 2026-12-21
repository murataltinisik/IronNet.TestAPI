using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.BlackListIps.Exceptions;

public class BlackListIpAlreadyExistsException : SafeException
{
    public BlackListIpAlreadyExistsException(string message) : base(message)
    {
    }
}