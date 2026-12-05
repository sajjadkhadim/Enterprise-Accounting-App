
using Accounting.FixedAssets.Application.Assets.DTOs;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class ExportFixedAssetRegisterService
{
    private readonly GetFixedAssetRegisterService _registerService;

    public ExportFixedAssetRegisterService(
        GetFixedAssetRegisterService registerService)
    {
        _registerService = registerService;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        FixedAssetRegisterQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        const int exportPageSize = 200;

        var firstPage = await _registerService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            query with { Page = 1, PageSize = exportPageSize },
            cancellationToken);

        var items = firstPage.Items.ToList();

        for (var page = 2; page <= firstPage.TotalPages; page++)
        {
            var result = await _registerService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                query with
                {
                    Page = page,
                    PageSize = exportPageSize
                },
                cancellationToken);

            items.AddRange(result.Items);
        }

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Fixed Asset Register");

        var headers = new[]
        {
            "Asset Code",
            "Asset Name",
            "Category",
            "Serial Number",
            "Acquisition Date",
            "Acquisition Cost",
            "Residual Value",
            "Accumulated Depreciation",
            "Accumulated Impairment",
            "Revaluation Adjustment",
            "Net Book Value",
            "Currency",
            "Depreciation Method",
            "Asset Status"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = worksheet.Range(1, 1, 1, headers.Length);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.WrapText = true;

        var currentRow = 2;

        foreach (var item in items)
        {
            worksheet.Cell(currentRow, 1).Value = item.AssetCode;
            worksheet.Cell(currentRow, 2).Value = item.Name;
            worksheet.Cell(currentRow, 3).Value = item.CategoryName;
            worksheet.Cell(currentRow, 4).Value = item.SerialNumber ?? string.Empty;
            worksheet.Cell(currentRow, 5).Value =
                item.AcquisitionDate.ToDateTime(TimeOnly.MinValue);

            worksheet.Cell(currentRow, 6).Value = item.AcquisitionCost;
            worksheet.Cell(currentRow, 7).Value = item.ResidualValue;
            worksheet.Cell(currentRow, 8).Value = item.AccumulatedDepreciation;
            worksheet.Cell(currentRow, 9).Value = item.AccumulatedImpairment;
            worksheet.Cell(currentRow, 10).Value = item.RevaluationAdjustment;
            worksheet.Cell(currentRow, 11).Value = item.NetBookValue;
            worksheet.Cell(currentRow, 12).Value = item.CurrencyCode;
            worksheet.Cell(currentRow, 13).Value = item.DepreciationMethod;
            worksheet.Cell(currentRow, 14).Value = item.Status;

            currentRow++;
        }

        if (currentRow > 2)
        {
            worksheet.Range(2, 5, currentRow - 1, 5)
                .Style.DateFormat.Format = "yyyy-MM-dd";

            worksheet.Range(2, 6, currentRow - 1, 11)
                .Style.NumberFormat.Format = "#,##0.00";
        }

        worksheet.SheetView.FreezeRows(1);
        worksheet.Columns().AdjustToContents();

        // Currency totals are kept separate to avoid combining
        // amounts denominated in different currencies.
        var summary = workbook.Worksheets.Add("Currency Summary");

        summary.Cell(1, 1).Value = "Currency";
        summary.Cell(1, 2).Value = "Asset Count";
        summary.Cell(1, 3).Value = "Acquisition Cost";
        summary.Cell(1, 4).Value = "Accumulated Depreciation";
        summary.Cell(1, 5).Value = "Accumulated Impairment";
        summary.Cell(1, 6).Value = "Revaluation Adjustment";
        summary.Cell(1, 7).Value = "Net Book Value";

        var summaryHeader = summary.Range(1, 1, 1, 7);
        summaryHeader.Style.Font.Bold = true;

        var currencyGroups = items.GroupBy(x => x.CurrencyCode)
            .OrderBy(x => x.Key);

        var summaryRow = 2;

        foreach (var group in currencyGroups)
        {
            summary.Cell(summaryRow, 1).Value = group.Key;
            summary.Cell(summaryRow, 2).Value = group.Count();
            summary.Cell(summaryRow, 3).Value = group.Sum(x => x.AcquisitionCost);
            summary.Cell(summaryRow, 4).Value = group.Sum(x => x.AccumulatedDepreciation);
            summary.Cell(summaryRow, 5).Value = group.Sum(x => x.AccumulatedImpairment);
            summary.Cell(summaryRow, 6).Value = group.Sum(x => x.RevaluationAdjustment);
            summary.Cell(summaryRow, 7).Value = group.Sum(x => x.NetBookValue);

            summaryRow++;
        }

        if (summaryRow > 2)
        {
            summary.Range(2, 3, summaryRow - 1, 7)
                .Style.NumberFormat.Format = "#,##0.00";
        }

        summary.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
