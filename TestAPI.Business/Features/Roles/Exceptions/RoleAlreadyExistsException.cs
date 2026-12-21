using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Roles.Exceptions;

public class RoleAlreadyExistsException : SafeException
{
    public RoleAlreadyExistsException(string message) : base(message)
    {
    }
}