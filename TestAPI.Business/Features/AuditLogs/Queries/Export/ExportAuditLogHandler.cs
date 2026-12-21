using ClosedXML.Excel;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.AuditLogs.Queries.Export;

public class ExportAuditLogHandler : IRequestHandler<ExportAuditLogQuery, ExportAuditLogResponse>
{
    private readonly IAuditLogRepository _auditLogRepository;

    public ExportAuditLogHandler(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task<ExportAuditLogResponse> Handle(ExportAuditLogQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all audit log records from the repository.
        IEnumerable<AuditLog> auditLogs = await _auditLogRepository.GetAllAsync(cancellationToken: cancellationToken);

        using XLWorkbook workbook = new();
        IXLWorksheet worksheet = workbook.Worksheets.Add("AuditLogs");

        // Define and style the header row.
        string[] headers = ["Id", "UserId", "Action", "EntityName", "EntityId", "OldValues", "NewValues", "IpAddress", "UserAgent", "CreatedAt"];
        for (int i = 0; i < headers.Length; i++)
        {
            IXLCell cell = worksheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2D6A4F");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        // Populate data rows with alternating background colors.
        int row = 2;
        foreach (AuditLog log in auditLogs)
        {
            worksheet.Cell(row, 1).Value = log.Id.ToString();
            worksheet.Cell(row, 2).Value = log.UserId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 3).Value = log.Action ?? string.Empty;
            worksheet.Cell(row, 4).Value = log.EntityName ?? string.Empty;
            worksheet.Cell(row, 5).Value = log.EntityId ?? string.Empty;
            worksheet.Cell(row, 6).Value = log.OldData ?? string.Empty;
            worksheet.Cell(row, 7).Value = log.NewData ?? string.Empty;
            worksheet.Cell(row, 8).Value = log.IpAddress ?? string.Empty;
            worksheet.Cell(row, 9).Value = $"{log.User?.Name} {log.User?.Surname}" ?? string.Empty;
            worksheet.Cell(row, 10).Value = log.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

            // Apply alternating row background for readability.
            if (row % 2 == 0)
                worksheet.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#F0F0F0");

            row++;
        }

        // Auto-fit columns and freeze the header row.
        worksheet.Columns().AdjustToContents();
        worksheet.SheetView.FreezeRows(1);

        using MemoryStream stream = new();
        workbook.SaveAs(stream);

        // Return the response with the Excel file content.
        return new ExportAuditLogResponse { FileContent = stream.ToArray() };
    }
}