using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.MetaDataKeys.Exceptions;

public class MetaDataKeyNotFoundException : SafeException
{
    public MetaDataKeyNotFoundException(string message) : base(message)
    {
    }
}