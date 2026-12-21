using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.MetaDataKeys.Exceptions;

public class MetaDataKeyNotDeletedException : SafeException
{
    public MetaDataKeyNotDeletedException(string message) : base(message)
    {
    }
}