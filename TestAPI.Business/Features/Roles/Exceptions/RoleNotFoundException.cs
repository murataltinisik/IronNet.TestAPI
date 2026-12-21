using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Roles.Exceptions;

public class RoleNotFoundException : SafeException
{
    public RoleNotFoundException(string message) : base(message)
    {
    }
}