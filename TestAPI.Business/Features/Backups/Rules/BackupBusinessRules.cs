using IronNet.Core.Attributes;
using IronNet.Core.Interfaces;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Backups.Exceptions;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Backups.Rules;

[BusinessRule]
public class BackupBusinessRules
{
    private readonly IBackupRepository _backupRepository;
    private readonly ILocalizationService _localizationService;

    public BackupBusinessRules(IBackupRepository backupRepository, ILocalizationService localizationService)
    {
        _backupRepository = backupRepository;
        _localizationService = localizationService;
    }
    
    public async Task<Backup> MustBeByIdAsync(Guid id, bool withDeleted = false, CancellationToken cancellationToken = default)
    {
        // Fetch the backup record by its unique identifier.
        // When withDeleted is true, soft-deleted records are included as well.
        Backup? backup = await _backupRepository.GetByIdAsync(id, withDeleted, cancellationToken: cancellationToken);

        // Stop the operation if no backup exists with the given identifier.
        if (backup is null)
            throw new BackupNotFoundException(_localizationService.Translate("Exceptions.Backup.NotFound"));

        // Return the backup so the caller can continue without querying it again.
        return backup;
    }
    
    public FileInfo MustBeInBackups(string backupPath, string backupFileName)
    {
        // Build the full archive path inside the backups folder.
        string filePath = Path.GetFullPath(Path.Combine(backupPath, $"{backupFileName}.zip"));
        string rootPath = Path.GetFullPath(backupPath);

        // Prevent path traversal: the resolved file must stay inside the backups folder.
        if (!filePath.StartsWith(rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new BackupNotFoundException(_localizationService.Translate("Exceptions.Backup.NotFoundInBackupsFolder"));

        FileInfo file = new(filePath);

        // The database record may exist while the physical archive has been removed.
        if (!file.Exists)
            throw new BackupNotFoundException(_localizationService.Translate("Exceptions.Backup.NotFoundInBackupsFolder"));

        return file;
    }
}