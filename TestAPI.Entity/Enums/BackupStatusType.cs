namespace TestAPI.Entity.Enums;

public enum BackupStatusType
{
    /// <summary>
    /// Backup has been requested but not started yet.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Backup is currently being created.
    /// </summary>
    Running = 1,

    /// <summary>
    /// Backup has been created successfully and is ready to download.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Backup process failed. See <see cref="Backup.ErrorMessage"/> for details.
    /// </summary>
    Failed = 3
}