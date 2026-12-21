using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.ApiKeys.Exceptions;

public class ApiKeyInvalidException : SafeException
{
    public ApiKeyInvalidException(string message) : base(message) { }
}