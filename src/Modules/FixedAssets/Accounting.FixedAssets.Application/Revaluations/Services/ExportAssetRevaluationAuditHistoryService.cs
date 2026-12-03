
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Accounting.FixedAssets.Domain.Revaluations.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Revaluations.Services;

public sealed class ExportAssetRevaluationAuditHistoryService
{
    private const int BatchSize = 500;

    private readonly IAssetRevaluationRepository _revaluationRepository;
    private readonly IAssetRevaluationAuditLogRepository _auditLogRepository;

    public ExportAssetRevaluationAuditHistoryService(
        IAssetRevaluationRepository revaluationRepository,
        IAssetRevaluationAuditLogRepository auditLogRepository)
    {
        _revaluationRepository = revaluationRepository;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid revaluationId,
        AssetRevaluationAuditAction? action = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            revaluationId == Guid.Empty)
            throw new ArgumentException("Valid tenant, company, accounting book and revaluation IDs are required.");

        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            throw new ArgumentException("From date cannot be later than to date.");

        var revaluation = await _revaluationRepository.GetByIdAsync(
            tenantId, companyId, accountingBookId, revaluationId, cancellationToken);

        if (revaluation is null)
            throw new KeyNotFoundException("Asset revaluation was not found.");

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Revaluation Audit History");

        var headers = new[]
        {
            "Audit ID",
            "Revaluation ID",
            "Reference Number",
            "Action",
            "Performed By User ID",
            "Performed At (UTC)",
            "Reason",
            "Previous Carrying Value",
            "New Carrying Value",
            "Journal Entry ID"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        var row = 2;
        var page = 1;

        while (true)
        {
            var result = await _auditLogRepository.GetByRevaluationIdAsync(
                tenantId,
                revaluationId,
                page,
                BatchSize,
                action,
                fromDate,
                toDate,
                cancellationToken);

            foreach (var item in result.Items)
            {
                worksheet.Cell(row, 1).Value = item.Id.ToString();
                worksheet.Cell(row, 2).Value = item.RevaluationId.ToString();
                worksheet.Cell(row, 3).Value = revaluation.ReferenceNumber;
                worksheet.Cell(row, 4).Value = item.Action.ToString();
                worksheet.Cell(row, 5).Value = item.PerformedByUserId.ToString();
                worksheet.Cell(row, 6).Value = item.PerformedAtUtc;
                worksheet.Cell(row, 7).Value = item.Reason ?? string.Empty;

                if (item.PreviousCarryingValue.HasValue)
                    worksheet.Cell(row, 8).Value = item.PreviousCarryingValue.Value;

                if (item.NewCarryingValue.HasValue)
                    worksheet.Cell(row, 9).Value = item.NewCarryingValue.Value;

                if (item.JournalEntryId.HasValue)
                    worksheet.Cell(row, 10).Value = item.JournalEntryId.Value.ToString();

                row++;
            }

            if (result.Items.Count < BatchSize)
                break;

            page++;
        }

        worksheet.Column(6).Style.DateFormat.Format = "yyyy-mm-dd hh:mm:ss";
        worksheet.Columns(8, 9).Style.NumberFormat.Format = "#,##0.00";
        worksheet.SheetView.FreezeRows(1);
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}
