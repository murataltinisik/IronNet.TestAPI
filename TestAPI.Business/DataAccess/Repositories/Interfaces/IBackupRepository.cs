using IronNet.Core.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Repositories.Interfaces;

public interface IBackupRepository : IAsyncRepository<Backup, Guid>
{
    /// <summary>
    /// Creates a full SQL Server backup (.bak) of the current database at the given path.
    /// </summary>
    Task BackupDatabaseAsync(string filePath, CancellationToken cancellationToken = default);
}