using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.MetaDataKeys.Exceptions;

public class DuplicateMetaDataKeyException : SafeException
{
    public DuplicateMetaDataKeyException(string message) : base(message) { }
}