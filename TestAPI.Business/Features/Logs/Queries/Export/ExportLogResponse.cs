namespace TestAPI.Business.Features.Logs.Queries.Export;

/// <summary>
/// Contains the generated Excel file as a byte array ready to be streamed to the client.
/// </summary>
public class ExportLogResponse
{
    /// <summary>The Excel file content as a raw byte array.</summary>
    public byte[] FileContent { get; set; } = [];

    /// <summary>The MIME type of the file (application/vnd.openxmlformats-officedocument.spreadsheetml.sheet).</summary>
    public string ContentType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>The suggested file name for the downloaded Excel file.</summary>
    public string FileName => $"logs-{DateTime.UtcNow:yyyy-MM-dd}.xlsx";
}