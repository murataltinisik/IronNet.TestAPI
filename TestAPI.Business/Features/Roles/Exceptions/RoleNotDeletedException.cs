using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Roles.Exceptions;

public class RoleNotDeletedException : SafeException
{
    public RoleNotDeletedException(string message) : base(message)
    {
    }
}