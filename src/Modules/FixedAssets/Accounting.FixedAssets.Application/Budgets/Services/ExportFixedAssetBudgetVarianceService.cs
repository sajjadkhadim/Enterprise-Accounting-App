
using Accounting.FixedAssets.Application.Budgets.DTOs;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class ExportFixedAssetBudgetVarianceService
{
    private readonly GetFixedAssetBudgetVarianceService _reportService;

    public ExportFixedAssetBudgetVarianceService(
        GetFixedAssetBudgetVarianceService reportService)
    {
        _reportService = reportService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetBudgetVarianceQuery query,
        CancellationToken cancellationToken = default)
    {
        var report = await _reportService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);

        using var workbook = new XLWorkbook();

        var sheet = workbook.Worksheets.Add("Budget Variance");

        sheet.Cell(1, 1).Value = "Fixed Asset Budget Variance";
        sheet.Range(1, 1, 1, 9).Merge();
        sheet.Cell(1, 1).Style.Font.Bold = true;
        sheet.Cell(1, 1).Style.Font.FontSize = 16;

        sheet.Cell(3, 1).Value = "Fiscal Year";
        sheet.Cell(3, 2).Value = report.FiscalYear;

        sheet.Cell(4, 1).Value = "Currency";
        sheet.Cell(4, 2).Value = report.CurrencyCode;

        sheet.Cell(5, 1).Value = "Total Budget";
        sheet.Cell(5, 2).Value = report.TotalBudgetAmount;

        sheet.Cell(6, 1).Value = "Total Actual";
        sheet.Cell(6, 2).Value = report.TotalActualAmount;

        sheet.Cell(7, 1).Value = "Remaining Budget";
        sheet.Cell(7, 2).Value = report.RemainingBudget;

        sheet.Cell(8, 1).Value = "Utilization";
        sheet.Cell(8, 2).Value = report.UtilizationPercentage / 100m;
        sheet.Cell(8, 2).Style.NumberFormat.Format = "0.00%";

        var headers = new[]
        {
            "Category Code",
            "Category Name",
            "Budget Amount",
            "Actual Amount",
            "Remaining Budget",
            "Utilization %",
            "Planned Quantity",
            "Actual Quantity",
            "Quantity Variance"
        };

        var headerRow = 11;

        for (var i = 0; i < headers.Length; i++)
        {
            sheet.Cell(headerRow, i + 1).Value = headers[i];
        }

        var header = sheet.Range(
            headerRow, 1, headerRow, headers.Length);

        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.LightGray;
        header.Style.Alignment.WrapText = true;

        var row = headerRow + 1;

        foreach (var line in report.Lines)
        {
            sheet.Cell(row, 1).Value = line.CategoryCode;
            sheet.Cell(row, 2).Value = line.CategoryName;
            sheet.Cell(row, 3).Value = line.BudgetAmount;
            sheet.Cell(row, 4).Value = line.ActualAmount;
            sheet.Cell(row, 5).Value = line.RemainingBudget;
            sheet.Cell(row, 6).Value =
                line.UtilizationPercentage / 100m;
            sheet.Cell(row, 7).Value = line.PlannedQuantity;
            sheet.Cell(row, 8).Value = line.ActualQuantity;
            sheet.Cell(row, 9).Value = line.QuantityVariance;

            row++;
        }

        if (row > headerRow + 1)
        {
            sheet.Range(
                headerRow + 1, 3, row - 1, 5)
                .Style.NumberFormat.Format = "#,##0.00";

            sheet.Range(
                headerRow + 1, 6, row - 1, 6)
                .Style.NumberFormat.Format = "0.00%";

            sheet.Range(
                headerRow + 1, 7, row - 1, 9)
                .Style.NumberFormat.Format = "#,##0";
        }

        sheet.Range("B5:B7")
            .Style.NumberFormat.Format = "#,##0.00";

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
