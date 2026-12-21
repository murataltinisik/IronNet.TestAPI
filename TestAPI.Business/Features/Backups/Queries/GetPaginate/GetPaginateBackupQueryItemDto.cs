using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Backups.Queries.GetPaginate;

public class GetPaginateBackupQueryItemDto
{
    public Guid Id { get; set; }
    public Guid CreatedUserId { get; set; }
    public long? FileSize { get; set; }
    public string? FileName { get; set; }
    public long? ProcessTime { get; set; }
    public BackupFileType? FileType { get; set; }
    public BackupStatusType? Status { get; set; }
    
    // User
    public string? UserName { get; set; }
    public string? UserSurname { get; set; }
}