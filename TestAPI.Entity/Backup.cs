using IronNet.Core.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Entity;

/// <summary>
/// Represents a full system backup archive containing the database dump
/// and the contents of the wwwroot and storage directories.
/// </summary>
public class Backup : Entity<Guid>
{
    /// <summary>
    /// Identifier of the user who initiated the backup.
    /// </summary>
    public Guid CreatedUserId { get; set; }

    /// <summary>
    /// Name of the generated archive file (e.g. "backup_2026-11-17_1931.zip").
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// File extension / archive format of the backup (e.g. "zip").
    /// </summary>
    public BackupFileType FileType { get; set; } = BackupFileType.Zip;

    /// <summary>
    /// Size of the archive file in bytes. Null until the backup is completed.
    /// </summary>
    public long? FileSize { get; set; }

    /// <summary>
    /// Total time taken to create the backup, in milliseconds.
    /// Null until the backup is completed or failed.
    /// </summary>
    public long? ProcessTime { get; set; }

    /// <summary>
    /// Current state of the backup process.
    /// </summary>
    public BackupStatusType Status { get; set; } = BackupStatusType.Pending;
    
    // Navigation Properties
    public User? CreatedUser { get; set; }
}