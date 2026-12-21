using IronNet.Core.Querying;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Backups.Queries;

/// <summary>
/// What clients may filter and sort Backups lists on (?filter=…&amp;sort=…), by the names of the
/// list items. Anything not listed, such as secrets and hashes, cannot be filtered or sorted on.
/// </summary>
public static class BackupQueryFields
{
    public static readonly QueryFields<Backup> Fields = new QueryFields<Backup>()
        .Field("fileName", x => x.FileName)
        .Field("fileType", x => x.FileType)
        .Field("fileSize", x => x.FileSize)
        .Field("processTime", x => x.ProcessTime)
        .Field("status", x => x.Status)
        .Field("createdUserId", x => x.CreatedUserId, sort: false)
        .Field("createdAt", x => x.CreatedAt);
}
