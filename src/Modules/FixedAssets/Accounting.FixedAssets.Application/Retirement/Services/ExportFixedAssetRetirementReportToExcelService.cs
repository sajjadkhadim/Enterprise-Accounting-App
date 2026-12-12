
using Accounting.FixedAssets.Domain.Retirement.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class ExportFixedAssetRetirementReportToExcelService
{
    private readonly IFixedAssetRetirementRepository _repository;

    public ExportFixedAssetRetirementReportToExcelService(
        IFixedAssetRetirementRepository repository)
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
        var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

        var retirements = (await _repository.GetAllAsync(
                tenantId, companyId, accountingBookId, cancellationToken))
            .Where(x => x.CurrencyCode == normalizedCurrency)
            .Where(x => !fromDate.HasValue || x.RetirementDate >= fromDate.Value)
            .Where(x => !toDate.HasValue || x.RetirementDate <= toDate.Value)
            .OrderByDescending(x => x.RetirementDate)
            .ToList();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Asset Retirements");

        worksheet.Cell(1, 1).Value = "Fixed Asset Retirement Report";
        worksheet.Range(1, 1, 1, 10).Merge();
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 16;

        var headers = new[]
        {
            "Retirement Date",
            "Fixed Asset ID",
            "Reason",
            "Description",
            "Decommissioning Cost",
            "Currency",
            "Status",
            "Evidence Reference",
            "Created At (UTC)",
            "Completed At (UTC)"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(3, column + 1).Value = headers[column];
            worksheet.Cell(3, column + 1).Style.Font.Bold = true;
        }

        var row = 4;

        foreach (var item in retirements)
        {
            worksheet.Cell(row, 1).Value = item.RetirementDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 2).Value = item.FixedAssetId.ToString();
            worksheet.Cell(row, 3).Value = item.Reason.ToString();
            worksheet.Cell(row, 4).Value = item.Description;
            worksheet.Cell(row, 5).Value = item.DecommissioningCost;
            worksheet.Cell(row, 6).Value = item.CurrencyCode;
            worksheet.Cell(row, 7).Value = item.Status.ToString();
            worksheet.Cell(row, 8).Value = item.EvidenceReference ?? string.Empty;
            worksheet.Cell(row, 9).Value = item.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss");
            worksheet.Cell(row, 10).Value =
                item.CompletedAtUtc?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;

            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
