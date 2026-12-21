using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserRoles.Exceptions;

public class UserRoleNotFoundException : SafeException
{
    public UserRoleNotFoundException(string message) : base(message)
    {
    }
}