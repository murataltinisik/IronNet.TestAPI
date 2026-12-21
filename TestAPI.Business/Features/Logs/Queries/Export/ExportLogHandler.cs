using ClosedXML.Excel;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Logs.Queries.Export;

public class ExportLogHandler : IRequestHandler<ExportLogQuery, ExportLogResponse>
{
    private readonly ILogRepository _logRepository;

    public ExportLogHandler(ILogRepository logRepository)
        => _logRepository = logRepository;

    public async Task<ExportLogResponse> Handle(ExportLogQuery request, CancellationToken cancellationToken)
    {
        // Fetch all log entries ordered by creation date descending.
        IEnumerable<Log> logs = await _logRepository.GetAllAsync(
            orderBy: source => source.OrderByDescending(x => x.CreatedAt),
            cancellationToken: cancellationToken);

        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("Logs");

        // Write header row
        string[] headers =
        [
            "Id", "Level", "Message", "Exception", "Created At",
            "User Id", "IP Address", "Request Path", "Request Method",
            "Response Status", "Execution Time (ms)", "Environment", "Correlation Id"
        ];

        for (int i = 0; i < headers.Length; i++)
        {
            IXLCell cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(31, 73, 125);
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        // Write data rows
        int row = 2;
        foreach (Log log in logs)
        {
            sheet.Cell(row, 1).Value = log.Id;
            sheet.Cell(row, 2).Value = log.Level;
            sheet.Cell(row, 3).Value = log.Message ?? string.Empty;
            sheet.Cell(row, 4).Value = log.Exception ?? string.Empty;
            sheet.Cell(row, 5).Value = log.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            sheet.Cell(row, 6).Value = log.UserId?.ToString() ?? string.Empty;
            sheet.Cell(row, 7).Value = log.IpAddress ?? string.Empty;
            sheet.Cell(row, 8).Value = log.RequestPath ?? string.Empty;
            sheet.Cell(row, 9).Value = log.RequestMethod ?? string.Empty;
            sheet.Cell(row, 10).Value = log.ResponseStatusCode?.ToString() ?? string.Empty;
            sheet.Cell(row, 11).Value = log.ExecutionTimeMs?.ToString() ?? string.Empty;
            sheet.Cell(row, 12).Value = log.Environment ?? string.Empty;
            sheet.Cell(row, 13).Value = log.CorrelationId?.ToString() ?? string.Empty;

            // Alternate row background for readability
            if (row % 2 == 0)
                sheet.Row(row).Style.Fill.BackgroundColor = XLColor.FromArgb(242, 242, 242);

            row++;
        }

        // Auto-fit all columns
        sheet.Columns().AdjustToContents();

        // Freeze the header row so it stays visible while scrolling
        sheet.SheetView.FreezeRows(1);

        using MemoryStream stream = new();
        workbook.SaveAs(stream);

        return new ExportLogResponse { FileContent = stream.ToArray() };
    }
}