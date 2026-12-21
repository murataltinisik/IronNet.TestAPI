using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Backups.Exceptions;

public class BackupNotFoundException : SafeException
{
    public BackupNotFoundException(string message) : base(message)
    {
    }
}