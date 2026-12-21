using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Permissions.Exceptions;

public class PermissionNotDeletedException : SafeException
{
    public PermissionNotDeletedException(string message) : base(message)
    {
    }
}