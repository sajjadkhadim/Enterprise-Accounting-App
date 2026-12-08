
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class ExportFixedAssetDepreciationVarianceService
{
    private readonly GetFixedAssetDepreciationVarianceService _reportService;

    public ExportFixedAssetDepreciationVarianceService(
        GetFixedAssetDepreciationVarianceService reportService)
    {
        _reportService = reportService;
    }

    public async Task<ExportFixedAssetDepreciationVarianceResponse> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationVarianceQuery query,
        CancellationToken cancellationToken = default)
    {
        var report = await _reportService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Depreciation Variance");

        worksheet.Cell(1, 1).Value = "Fixed Asset Depreciation Variance Report";
        worksheet.Range(1, 1, 1, 10).Merge();
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 16;

        worksheet.Cell(2, 1).Value = "Period Start";
        worksheet.Cell(2, 2).Value = report.PeriodStartDate.ToString("yyyy-MM-dd");
        worksheet.Cell(3, 1).Value = "Period End";
        worksheet.Cell(3, 2).Value = report.PeriodEndDate.ToString("yyyy-MM-dd");

        worksheet.Cell(5, 1).Value = "Total Assets";
        worksheet.Cell(5, 2).Value = report.TotalAssets;
        worksheet.Cell(6, 1).Value = "Total Forecast Depreciation";
        worksheet.Cell(6, 2).Value = report.TotalForecastDepreciation;
        worksheet.Cell(7, 1).Value = "Total Actual Depreciation";
        worksheet.Cell(7, 2).Value = report.TotalActualDepreciation;
        worksheet.Cell(8, 1).Value = "Total Variance";
        worksheet.Cell(8, 2).Value = report.TotalVariance;
        worksheet.Cell(9, 1).Value = "Fully Posted Assets";
        worksheet.Cell(9, 2).Value = report.FullyPostedAssets;
        worksheet.Cell(10, 1).Value = "Partially Posted Assets";
        worksheet.Cell(10, 2).Value = report.PartiallyPostedAssets;
        worksheet.Cell(11, 1).Value = "Not Posted Assets";
        worksheet.Cell(11, 2).Value = report.NotPostedAssets;

        var headerRow = 14;
        var headers = new[]
        {
            "Asset Code",
            "Asset Name",
            "Currency",
            "Period Start",
            "Period End",
            "Forecast Depreciation",
            "Actual Depreciation",
            "Variance",
            "Variance %",
            "Fully Posted"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(headerRow, column + 1).Value = headers[column];
        }

        var header = worksheet.Range(
            headerRow, 1, headerRow, headers.Length);

        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.LightGray;

        var row = headerRow + 1;

        foreach (var item in report.Items)
        {
            worksheet.Cell(row, 1).Value = item.AssetCode;
            worksheet.Cell(row, 2).Value = item.AssetName;
            worksheet.Cell(row, 3).Value = item.CurrencyCode;
            worksheet.Cell(row, 4).Value = item.PeriodStartDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 5).Value = item.PeriodEndDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 6).Value = item.ForecastDepreciation;
            worksheet.Cell(row, 7).Value = item.ActualDepreciation;
            worksheet.Cell(row, 8).Value = item.Variance;
            worksheet.Cell(row, 9).Value = item.VariancePercentage;
            worksheet.Cell(row, 10).Value = item.IsFullyPosted ? "Yes" : "No";

            row++;
        }

        worksheet.Columns().AdjustToContents();

        worksheet.SheetView.FreezeRows(headerRow);
        worksheet.Range(
            headerRow + 1, 6,
            Math.Max(row - 1, headerRow + 1), 9)
            .Style.NumberFormat.Format = "#,##0.00;[Red]-#,##0.00";

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var fileName =
            $"fixed-asset-depreciation-variance-{report.PeriodStartDate:yyyyMMdd}-{report.PeriodEndDate:yyyyMMdd}.xlsx";

        return new ExportFixedAssetDepreciationVarianceResponse(
            stream.ToArray(),
            fileName,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
    }
}
