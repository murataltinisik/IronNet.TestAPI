using System.Diagnostics;
using System.IO.Compression;
using AutoMapper;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Backups.Rules;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Backups.Commands.Create;

public class CreateBackupHandler : IRequestHandler<CreateBackupCommand, CreateBackupResponse>
{
    private readonly IMapper _mapper;
    private readonly IBackupRepository _backupRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ICurrentUserService _currentUserService;
    private readonly BackupBusinessRules _backupBusinessRules;

    public CreateBackupHandler(IMapper mapper, IBackupRepository backupRepository, UserBusinessRules userBusinessRules, ICurrentUserService currentUserService, BackupBusinessRules backupBusinessRules)
    {
        _mapper = mapper;
        _backupRepository = backupRepository;
        _userBusinessRules = userBusinessRules;
        _currentUserService = currentUserService;
        _backupBusinessRules = backupBusinessRules;
    }

    public async Task<CreateBackupResponse> Handle(CreateBackupCommand request, CancellationToken cancellationToken)
    {
        Guid.TryParse(_currentUserService.UserId, out Guid userId);

        // Ensure the current user exists and is allowed to perform the operation.
        User user = await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Measure how long the whole backup process takes.
        Stopwatch stopwatch = Stopwatch.StartNew();

        string appPath = Directory.GetCurrentDirectory();
        string wwwrootPath = Path.Combine(appPath, "wwwroot");
        string storagePath = Path.Combine(appPath, "Storage");
        string backupsPath = Path.Combine(appPath, "Backups");

        // Make sure the backups folder exists.
        Directory.CreateDirectory(backupsPath);

        // Build a unique file name: {name}_{timestamp}_{shortGuid}.
        string baseName = string.IsNullOrWhiteSpace(request.FileName) ? "backup" : request.FileName;
        string fileName = $"{baseName}_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
        string zipPath = Path.Combine(backupsPath, $"{fileName}.zip");
        string bacpacPath = Path.Combine(backupsPath, $"{fileName}.bacpac");

        try
        {
            // Export the database to a temporary .bacpac file.
            await _backupRepository.BackupDatabaseAsync(bacpacPath, cancellationToken);

            // Write the database export and both folders into a single zip archive.
            await using (FileStream zipStream = new(zipPath, FileMode.CreateNew))
            using (ZipArchive archive = new(zipStream, ZipArchiveMode.Create))
            {
                await archive.CreateEntryFromFileAsync(bacpacPath, $"database/{fileName}.bacpac", CompressionLevel.Optimal, cancellationToken);
                await AddDirectoryAsync(archive, wwwrootPath, "wwwroot", cancellationToken);
                await AddDirectoryAsync(archive, storagePath, "storage", cancellationToken);
            }
        }
        catch
        {
            // Remove the incomplete archive; the transaction is rolled back so no record is saved.
            if (File.Exists(zipPath)) File.Delete(zipPath);
            throw;
        }
        finally
        {
            // The .bacpac file is only needed inside the zip.
            if (File.Exists(bacpacPath)) File.Delete(bacpacPath);
        }

        stopwatch.Stop();

        // Create the record once all values are known; it is saved when the transaction commits.
        Backup backup = _mapper.Map<Backup>(request);
        backup.CreatedUserId = userId;
        backup.FileName = fileName;
        backup.FileType = BackupFileType.Zip;
        backup.Status = BackupStatusType.Completed;
        backup.FileSize = new FileInfo(zipPath).Length;
        backup.ProcessTime = stopwatch.ElapsedMilliseconds;

        await _backupRepository.AddAsync(backup, cancellationToken);

        return _mapper.Map<CreateBackupResponse>(backup);
    }

    /// <summary>
    /// Adds every file under the given folder to the archive, preserving the folder structure.
    /// </summary>
    private static async Task AddDirectoryAsync(ZipArchive archive, string sourcePath, string entryRoot, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(sourcePath)) return;

        foreach (string filePath in Directory.EnumerateFiles(sourcePath, "*", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Zip entries must use forward slashes regardless of the operating system.
            string relativePath = Path.GetRelativePath(sourcePath, filePath).Replace('\\', '/');
            ZipArchiveEntry entry = archive.CreateEntry($"{entryRoot}/{relativePath}", CompressionLevel.Optimal);

            // FileShare.ReadWrite allows files that are currently in use (e.g. logs) to be read.
            await using FileStream source = new(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            await using Stream target = entry.Open();
            await source.CopyToAsync(target, cancellationToken);
        }
    }
}