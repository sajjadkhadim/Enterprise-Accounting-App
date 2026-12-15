using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Capitalization.Services;

public sealed class ExportFixedAssetCipPeriodCloseExcelService
{
    private readonly IFixedAssetCipPeriodCloseReportingService _reportingService;

    public ExportFixedAssetCipPeriodCloseExcelService(
        IFixedAssetCipPeriodCloseReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid fiscalPeriodId,
        CancellationToken cancellationToken = default)
    {
        var report = await _reportingService.GetPeriodCloseReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        if (report is null)
            throw new InvalidOperationException(
                "CIP period close record was not found.");

        using var workbook = new XLWorkbook();

        var summary = workbook.Worksheets.Add("Period Close Summary");

        summary.Cell(1, 1).Value = "CIP PERIOD-END CLOSE REPORT";
        summary.Cell(1, 1).Style.Font.Bold = true;
        summary.Cell(1, 1).Style.Font.FontSize = 16;

        summary.Cell(3, 1).Value = "Period Close ID";
        summary.Cell(3, 2).Value = report.PeriodCloseId.ToString();

        summary.Cell(4, 1).Value = "Accounting Book ID";
        summary.Cell(4, 2).Value = report.AccountingBookId.ToString();

        summary.Cell(5, 1).Value = "Fiscal Period ID";
        summary.Cell(5, 2).Value = report.FiscalPeriodId.ToString();

        summary.Cell(6, 1).Value = "Status";
        summary.Cell(6, 2).Value = report.Status;

        summary.Cell(7, 1).Value = "Closed At UTC";
        summary.Cell(7, 2).Value = report.ClosedAtUtc;
        summary.Cell(7, 2).Style.DateFormat.Format = "yyyy-MM-dd HH:mm:ss";

        summary.Cell(8, 1).Value = "Closed By User ID";
        summary.Cell(8, 2).Value = report.ClosedByUserId.ToString();

        summary.Cell(9, 1).Value = "Total Projects";
        summary.Cell(9, 2).Value = report.TotalProjects;

        summary.Cell(10, 1).Value = "Reconciled Projects";
        summary.Cell(10, 2).Value = report.ReconciledProjects;

        summary.Cell(11, 1).Value = "Total Accumulated Cost";
        summary.Cell(11, 2).Value = report.TotalAccumulatedCost;
        summary.Cell(11, 2).Style.NumberFormat.Format = "#,##0.00";

        summary.Cell(12, 1).Value = "Currency";
        summary.Cell(12, 2).Value = report.CurrencyCode;

        summary.Cell(13, 1).Value = "Closing Comments";
        summary.Cell(13, 2).Value = report.ClosingComments ?? "N/A";

        summary.Columns().AdjustToContents();

        var audit = workbook.Worksheets.Add("Audit History");

        var headers = new[]
        {
            "Action",
            "Performed At UTC",
            "Performed By User ID",
            "Comments"
        };

        for (var column = 0; column < headers.Length; column++)
            audit.Cell(1, column + 1).Value = headers[column];

        var headerRange = audit.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.WrapText = true;

        var currentRow = 2;

        foreach (var item in report.AuditHistory.OrderBy(x => x.PerformedAtUtc))
        {
            audit.Cell(currentRow, 1).Value = item.Action;
            audit.Cell(currentRow, 2).Value = item.PerformedAtUtc;
            audit.Cell(currentRow, 2).Style.DateFormat.Format =
                "yyyy-MM-dd HH:mm:ss";

            audit.Cell(currentRow, 3).Value = item.PerformedByUserId.ToString();
            audit.Cell(currentRow, 4).Value = item.Comments ?? "N/A";

            currentRow++;
        }

        audit.SheetView.FreezeRows(1);
        audit.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}