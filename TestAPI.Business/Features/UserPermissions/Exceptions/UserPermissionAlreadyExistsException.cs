using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserPermissions.Exceptions;

public class UserPermissionAlreadyExistsException : SafeException
{
    public UserPermissionAlreadyExistsException(string message) : base(message)
    {
    }
}