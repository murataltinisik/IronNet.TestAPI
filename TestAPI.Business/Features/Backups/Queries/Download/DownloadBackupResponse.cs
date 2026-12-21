namespace TestAPI.Business.Features.Backups.Queries.Download;

public class DownloadBackupResponse
{
    /// <summary>
    /// File name suggested to the client when saving the archive (e.g. "backup_2026-11-17_2007.zip").
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// Raw content of the backup archive.
    /// </summary>
    public byte[]? FileBytes { get; set; }

    /// <summary>
    /// MIME type of the archive (e.g. "application/zip").
    /// </summary>
    public string? ContentType { get; set; }
}