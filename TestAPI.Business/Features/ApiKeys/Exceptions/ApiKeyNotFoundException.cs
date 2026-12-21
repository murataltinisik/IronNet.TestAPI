using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.ApiKeys.Exceptions;

public class ApiKeyNotFoundException : SafeException
{
    public ApiKeyNotFoundException(string message) : base(message) { }
}