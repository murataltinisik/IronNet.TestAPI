namespace TestAPI.Entity.Enums;

/// <summary>
/// Archive formats supported for backup files.
/// </summary>
public enum BackupFileType
{
    /// <summary>
    /// ZIP archive (.zip).
    /// </summary>
    Zip = 0,

    /// <summary>
    /// Gzip-compressed TAR archive (.tar.gz).
    /// </summary>
    TarGz = 1
}