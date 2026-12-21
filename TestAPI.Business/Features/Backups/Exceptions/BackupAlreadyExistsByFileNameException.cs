using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.Backups.Exceptions;

public class BackupAlreadyExistsByFileNameException : SafeException
{
    public BackupAlreadyExistsByFileNameException(string message) : base(message)
    {
    }
}