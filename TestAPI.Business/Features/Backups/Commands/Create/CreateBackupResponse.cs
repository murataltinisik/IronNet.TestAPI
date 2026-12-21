using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Backups.Commands.Create;

public class CreateBackupResponse
{
    public Guid Id { get; set; }
    public long? FileSize { get; set; }
    public string? FileName { get; set; }
    public string? FileType { get; set; }
    public long? ProcessTime { get; set; }
    public BackupStatusType? Status { get; set; }
    public DateTime CreatedAt { get; set; }
}