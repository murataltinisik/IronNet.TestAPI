using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Backups.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Backups.Queries.Download;

public class DownloadBackupHandler : IRequestHandler<DownloadBackupQuery, DownloadBackupResponse>
{
    private readonly IBackupRepository _backupRepository;
    private readonly BackupBusinessRules _backupBusinessRules;

    public DownloadBackupHandler(IBackupRepository backupRepository, BackupBusinessRules backupBusinessRules)
    {
        _backupRepository = backupRepository;
        _backupBusinessRules = backupBusinessRules;
    }

    public async Task<DownloadBackupResponse> Handle(DownloadBackupQuery request, CancellationToken cancellationToken)
    {
        // Ensure the backup record exists before touching the file system.
        Backup backup = await _backupBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Resolve the folder where backup archives are stored.
        string backupPath = Path.Combine(Directory.GetCurrentDirectory(), "Backups");

        // Ensure the physical archive exists and stays inside the backups folder.
        FileInfo file = _backupBusinessRules.MustBeInBackups(backupPath, backup.FileName);

        // Read the archive content and return it together with its metadata.
        return new DownloadBackupResponse
        {
            FileName = file.Name,
            ContentType = "application/zip",
            FileBytes = await File.ReadAllBytesAsync(file.FullName, cancellationToken),
        };
    }
}