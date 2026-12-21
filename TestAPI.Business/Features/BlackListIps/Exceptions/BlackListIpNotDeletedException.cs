using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.BlackListIps.Exceptions;

public class BlackListIpNotDeletedException : SafeException
{
    public BlackListIpNotDeletedException(string message) : base(message)
    {
    }
}