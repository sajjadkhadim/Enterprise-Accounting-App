
using Accounting.FixedAssets.Application.Budgets.DTOs;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class ExportFixedAssetDepreciationForecastService
{
    private readonly GetFixedAssetDepreciationForecastService _forecastService;

    public ExportFixedAssetDepreciationForecastService(
        GetFixedAssetDepreciationForecastService forecastService)
    {
        _forecastService = forecastService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetDepreciationForecastQuery query,
        CancellationToken cancellationToken = default)
    {
        var forecast = await _forecastService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            query,
            cancellationToken);

        using var workbook = new XLWorkbook();

        // Forecast summary
        var summary = workbook.Worksheets.Add("Forecast Summary");

        summary.Cell("A1").Value = "FIXED ASSET DEPRECIATION FORECAST";
        summary.Range("A1:B1").Merge();
        summary.Cell("A1").Style.Font.Bold = true;
        summary.Cell("A1").Style.Font.FontSize = 16;

        summary.Cell("A3").Value = "Forecast Start Date";
        summary.Cell("B3").Value = forecast.StartDate.ToString("yyyy-MM-dd");

        summary.Cell("A4").Value = "Forecast End Date";
        summary.Cell("B4").Value = forecast.EndDate.ToString("yyyy-MM-dd");

        summary.Cell("A5").Value = "Currency";
        summary.Cell("B5").Value = forecast.CurrencyCode;

        summary.Cell("A6").Value = "Total Forecast Depreciation";
        summary.Cell("B6").Value = forecast.TotalForecastDepreciation;

        summary.Cell("B6").Style.NumberFormat.Format = "#,##0.00";
        summary.Cell("A6").Style.Font.Bold = true;
        summary.Cell("B6").Style.Font.Bold = true;

        // Period summary
        var periods = workbook.Worksheets.Add("Period Summary");

        var periodHeaders = new[]
        {
            "Period Start",
            "Period End",
            "Total Forecast Depreciation",
            "Asset Count",
            "Currency"
        };

        for (var i = 0; i < periodHeaders.Length; i++)
            periods.Cell(1, i + 1).Value = periodHeaders[i];

        var periodHeaderRange =
            periods.Range(1, 1, 1, periodHeaders.Length);

        periodHeaderRange.Style.Font.Bold = true;
        periodHeaderRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        periodHeaderRange.Style.Alignment.WrapText = true;

        var periodRow = 2;

        foreach (var period in forecast.PeriodSummaries)
        {
            periods.Cell(periodRow, 1).Value =
                period.PeriodStartDate.ToString("yyyy-MM-dd");

            periods.Cell(periodRow, 2).Value =
                period.PeriodEndDate.ToString("yyyy-MM-dd");

            periods.Cell(periodRow, 3).Value =
                period.TotalForecastDepreciation;

            periods.Cell(periodRow, 4).Value =
                period.AssetCount;

            periods.Cell(periodRow, 5).Value =
                period.CurrencyCode;

            periodRow++;
        }

        if (periodRow > 2)
        {
            periods.Range(2, 3, periodRow - 1, 3)
                .Style.NumberFormat.Format = "#,##0.00";

            periods.Range(1, 1, periodRow - 1, periodHeaders.Length)
                .CreateTable("ForecastPeriodSummaryTable");
        }

        periods.SheetView.FreezeRows(1);
        periods.Columns().AdjustToContents();

        // Asset details
        var details = workbook.Worksheets.Add("Forecast Details");

        var headers = new[]
        {
            "Asset Code",
            "Asset Name",
            "Category",
            "Depreciation Method",
            "Period Start",
            "Period End",
            "Opening Net Book Value",
            "Forecast Depreciation",
            "Closing Net Book Value",
            "Currency"
        };

        for (var i = 0; i < headers.Length; i++)
            details.Cell(1, i + 1).Value = headers[i];

        var headerRange = details.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        headerRange.Style.Alignment.WrapText = true;

        var row = 2;

        foreach (var line in forecast.Lines)
        {
            details.Cell(row, 1).Value = line.AssetCode;
            details.Cell(row, 2).Value = line.AssetName;
            details.Cell(row, 3).Value = line.CategoryName;
            details.Cell(row, 4).Value = line.DepreciationMethod;
            details.Cell(row, 5).Value = line.PeriodStartDate.ToString("yyyy-MM-dd");
            details.Cell(row, 6).Value = line.PeriodEndDate.ToString("yyyy-MM-dd");
            details.Cell(row, 7).Value = line.OpeningNetBookValue;
            details.Cell(row, 8).Value = line.ForecastDepreciation;
            details.Cell(row, 9).Value = line.ClosingNetBookValue;
            details.Cell(row, 10).Value = line.CurrencyCode;

            row++;
        }

        if (row > 2)
        {
            details.Range(2, 7, row - 1, 9)
                .Style.NumberFormat.Format = "#,##0.00";

            details.Range(1, 1, row - 1, headers.Length)
                .CreateTable("DepreciationForecastTable");
        }

        details.SheetView.FreezeRows(1);
        details.Columns().AdjustToContents();
        summary.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
