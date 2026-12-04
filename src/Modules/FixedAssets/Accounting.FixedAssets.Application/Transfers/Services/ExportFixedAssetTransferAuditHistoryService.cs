using Accounting.FixedAssets.Domain.Transfers.Enums;
using Accounting.FixedAssets.Domain.Transfers.Interfaces;
using ClosedXML.Excel;

namespace Accounting.FixedAssets.Application.Transfers.Services;

public sealed class ExportFixedAssetTransferAuditHistoryService
{
    private const int BatchSize = 500;

    private readonly IFixedAssetTransferRepository _transferRepository;
    private readonly IFixedAssetTransferAuditLogRepository _auditLogRepository;

    public ExportFixedAssetTransferAuditHistoryService(
        IFixedAssetTransferRepository transferRepository,
        IFixedAssetTransferAuditLogRepository auditLogRepository)
    {
        _transferRepository = transferRepository;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<byte[]> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid transferId,
        FixedAssetTransferAuditAction? action = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new ArgumentException(
                "From date cannot be later than to date.");
        }

        if (action.HasValue && !Enum.IsDefined(action.Value))
            throw new ArgumentException("Invalid audit action.");

        var transfer = await _transferRepository.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            transferId,
            cancellationToken);

        if (transfer is null)
            throw new InvalidOperationException(
                "Fixed asset transfer was not found.");

        var allLogs = new List<
            Accounting.FixedAssets.Domain.Transfers.Entities.FixedAssetTransferAuditLog>();

        var page = 1;
        int totalCount;

        do
        {
            var result = await _auditLogRepository.GetByTransferIdAsync(
                tenantId,
                transferId,
                page,
                BatchSize,
                action,
                fromDate,
                toDate,
                cancellationToken);

            totalCount = result.TotalCount;
            allLogs.AddRange(result.Items);

            page++;
        }
        while (allLogs.Count < totalCount);

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Transfer Audit History");

        var headers = new[]
        {
            "Audit ID",
            "Transfer ID",
            "Action",
            "Performed By User ID",
            "Performed At UTC",
            "Reason",
            "Previous Company ID",
            "New Company ID",
            "Previous Accounting Book ID",
            "New Accounting Book ID",
            "Previous Category ID",
            "New Category ID",
            "Source Journal Entry ID",
            "Destination Journal Entry ID",
            "Source Reversal Journal Entry ID",
            "Destination Reversal Journal Entry ID",
            "Previous Valuation Method",
            "New Valuation Method",
            "Previous Transfer Value",
            "New Transfer Value"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = worksheet.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        var row = 2;

        foreach (var log in allLogs)
        {
            worksheet.Cell(row, 1).Value = log.Id.ToString();
            worksheet.Cell(row, 2).Value = log.TransferId.ToString();
            worksheet.Cell(row, 3).Value = log.Action.ToString();
            worksheet.Cell(row, 4).Value = log.PerformedByUserId.ToString();
            worksheet.Cell(row, 5).Value = log.PerformedAtUtc;
            worksheet.Cell(row, 5).Style.DateFormat.Format =
                "yyyy-MM-dd HH:mm:ss";

            worksheet.Cell(row, 6).Value = log.Reason ?? string.Empty;
            worksheet.Cell(row, 7).Value = log.PreviousCompanyId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 8).Value = log.NewCompanyId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 9).Value = log.PreviousAccountingBookId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 10).Value = log.NewAccountingBookId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 11).Value = log.PreviousCategoryId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 12).Value = log.NewCategoryId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 13).Value = log.SourceJournalEntryId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 14).Value = log.DestinationJournalEntryId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 15).Value = log.SourceReversalJournalEntryId?.ToString() ?? string.Empty;
            worksheet.Cell(row, 16).Value = log.DestinationReversalJournalEntryId?.ToString() ?? string.Empty;

            worksheet.Cell(row, 17).Value =
                log.PreviousValuationMethod?.ToString() ?? string.Empty;
            worksheet.Cell(row, 18).Value =
                log.NewValuationMethod?.ToString() ?? string.Empty;

            if (log.PreviousTransferValue.HasValue)
            {
                worksheet.Cell(row, 19).Value =
                    log.PreviousTransferValue.Value;
                worksheet.Cell(row, 19).Style.NumberFormat.Format = "#,##0.00";
            }

            if (log.NewTransferValue.HasValue)
            {
                worksheet.Cell(row, 20).Value =
                    log.NewTransferValue.Value;
                worksheet.Cell(row, 20).Style.NumberFormat.Format = "#,##0.00";
            }

            row++;
        }

        worksheet.SheetView.FreezeRows(1);
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}