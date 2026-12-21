using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserRoles.Exceptions;

public class UserRoleAlreadyExistsException : SafeException
{
    public UserRoleAlreadyExistsException(string message) : base(message)
    {
    }
}