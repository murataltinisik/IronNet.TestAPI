using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.BlackListIps.Exceptions;

public class BlackListIpNotFoundException : SafeException
{
    public BlackListIpNotFoundException(string message) : base(message)
    {
    }
}