using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Permissions.Exceptions;

public class PermissionAlreadyExistsException : SafeException
{
    public PermissionAlreadyExistsException(string message) : base(message)
    {
    }
}