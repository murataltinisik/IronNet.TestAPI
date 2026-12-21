namespace TestAPI.Business.Features.AuditLogs.Queries.Export;

public class ExportAuditLogResponse
{
    /// <summary>The Excel file content as a raw byte array.</summary>
    public byte[] FileContent { get; set; } = [];

    /// <summary>The MIME type of the file (application/vnd.openxmlformats-officedocument.spreadsheetml.sheet).</summary>
    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>The suggested file name for the downloaded Excel file.</summary>
    public string FileName => $"logs-{DateTime.UtcNow:yyyy-MM-dd}.xlsx";
}