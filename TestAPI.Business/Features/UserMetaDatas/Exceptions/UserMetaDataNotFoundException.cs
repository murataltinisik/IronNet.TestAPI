using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserMetaDatas.Exceptions;

public class UserMetaDataNotFoundException : SafeException
{
    public UserMetaDataNotFoundException(string message) : base(message)
    {
    }
}