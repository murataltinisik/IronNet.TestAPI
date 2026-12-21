using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserPermissions.Exceptions;

public class UserPermissionNotFoundException : SafeException
{
    public UserPermissionNotFoundException(string message) : base(message)
    {
    }
}