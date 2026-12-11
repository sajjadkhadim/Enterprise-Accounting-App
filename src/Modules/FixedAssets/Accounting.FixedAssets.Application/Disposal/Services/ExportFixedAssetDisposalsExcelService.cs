
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class ExportFixedAssetDisposalsExcelService
{
    private readonly IFixedAssetDisposalRepository _repository;

    public ExportFixedAssetDisposalsExcelService(
        IFixedAssetDisposalRepository repository)
    {
        _repository = repository;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        string currencyCode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, and accounting book are required.");
        }

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
        {
            throw new ArgumentException(
                "A valid three-character currency code is required.");
        }

        if (fromDate.HasValue &&
            toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new ArgumentException(
                "The start date cannot be later than the end date.");
        }

        var currency = currencyCode.Trim().ToUpperInvariant();

        var disposals = await _repository.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        var filtered = disposals
            .Where(x =>
                string.Equals(
                    x.CurrencyCode,
                    currency,
                    StringComparison.OrdinalIgnoreCase) &&
                (!fromDate.HasValue || x.DisposalDate >= fromDate.Value) &&
                (!toDate.HasValue || x.DisposalDate <= toDate.Value))
            .OrderByDescending(x => x.DisposalDate)
            .ToList();

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Asset Disposals");

        var headers = new[]
        {
            "Disposal ID",
            "Asset ID",
            "Disposal Date",
            "Method",
            "Scope",
            "Disposal Percentage",
            "Original Cost",
            "Accumulated Depreciation",
            "Accumulated Impairment",
            "Revaluation Adjustment",
            "Net Book Value",
            "Disposal Proceeds",
            "Disposal Costs",
            "Gain or Loss",
            "Currency",
            "Status",
            "Journal Entry ID",
            "Description",
            "Created At (UTC)",
            "Submitted At (UTC)",
            "Approved At (UTC)",
            "Rejected At (UTC)",
            "Posted At (UTC)",
            "Rejection Reason"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = worksheet.Range(
            1, 1, 1, headers.Length);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
        headerRange.Style.Alignment.WrapText = true;

        var row = 2;

        foreach (var disposal in filtered)
        {
            worksheet.Cell(row, 1).Value = disposal.Id.ToString();
            worksheet.Cell(row, 2).Value = disposal.FixedAssetId.ToString();
            worksheet.Cell(row, 3).Value = disposal.DisposalDate.ToDateTime(TimeOnly.MinValue);
            worksheet.Cell(row, 4).Value = disposal.DisposalMethod.ToString();
            worksheet.Cell(row, 5).Value = disposal.DisposalScope.ToString();
            worksheet.Cell(row, 6).Value = disposal.DisposalPercentage;
            worksheet.Cell(row, 7).Value = disposal.OriginalCost;
            worksheet.Cell(row, 8).Value = disposal.AccumulatedDepreciation;
            worksheet.Cell(row, 9).Value = disposal.AccumulatedImpairment;
            worksheet.Cell(row, 10).Value = disposal.RevaluationAdjustment;
            worksheet.Cell(row, 11).Value = disposal.NetBookValue;
            worksheet.Cell(row, 12).Value = disposal.DisposalProceeds;
            worksheet.Cell(row, 13).Value = disposal.DisposalCosts;
            worksheet.Cell(row, 14).Value = disposal.GainOrLoss;
            worksheet.Cell(row, 15).Value = disposal.CurrencyCode;
            worksheet.Cell(row, 16).Value = disposal.Status.ToString();
            worksheet.Cell(row, 17).Value =
                disposal.JournalEntryId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 18).Value = disposal.Description ?? string.Empty;
            worksheet.Cell(row, 19).Value = disposal.CreatedAtUtc;
            worksheet.Cell(row, 20).Value =
                disposal.SubmittedAtUtc?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
            worksheet.Cell(row, 21).Value =
                disposal.ApprovedAtUtc?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
            worksheet.Cell(row, 22).Value =
                disposal.RejectedAtUtc?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
            worksheet.Cell(row, 23).Value =
                disposal.PostedAtUtc?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
            worksheet.Cell(row, 24).Value =
                disposal.RejectionReason ?? string.Empty;

            row++;
        }

        worksheet.Columns().AdjustToContents();
        worksheet.SheetView.FreezeRows(1);
        worksheet.RangeUsed()?.SetAutoFilter();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
