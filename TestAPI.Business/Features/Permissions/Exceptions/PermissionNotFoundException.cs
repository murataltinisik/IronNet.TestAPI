using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Permissions.Exceptions;

public class PermissionNotFoundException : SafeException
{
    public PermissionNotFoundException(string message) : base(message)
    {
    }
}