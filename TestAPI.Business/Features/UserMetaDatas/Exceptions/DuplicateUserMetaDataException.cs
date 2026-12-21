using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserMetaDatas.Exceptions;

public class DuplicateUserMetaDataException : SafeException
{
    public DuplicateUserMetaDataException(string message) : base(message)
    {
    }
}