
using Accounting.FixedAssets.Domain.Disposal.Enums;
using Accounting.FixedAssets.Domain.Disposal.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Disposal.Services;

public sealed class ExportFixedAssetDisposalsPdfService
{
    private readonly IFixedAssetDisposalRepository _disposalRepository;

    public ExportFixedAssetDisposalsPdfService(
        IFixedAssetDisposalRepository disposalRepository)
    {
        _disposalRepository = disposalRepository;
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
            throw new ArgumentException("Tenant, company, and accounting book are required.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            throw new ArgumentException("The start date cannot be after the end date.");

        var disposals = (await _disposalRepository.GetAllAsync(
                tenantId, companyId, accountingBookId, cancellationToken))
            .Where(x => x.CurrencyCode == currencyCode.Trim().ToUpperInvariant())
            .Where(x => !fromDate.HasValue || x.DisposalDate >= fromDate.Value)
            .Where(x => !toDate.HasValue || x.DisposalDate <= toDate.Value)
            .OrderByDescending(x => x.DisposalDate)
            .ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A3.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(7));

                page.Header()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("FIXED ASSET DISPOSAL REPORT")
                            .FontSize(16)
                            .Bold();

                        column.Item()
                            .Text($"Currency: {currencyCode.Trim().ToUpperInvariant()} | " +
                                  $"Period: {fromDate?.ToString("yyyy-MM-dd") ?? "Beginning"} " +
                                  $"to {toDate?.ToString("yyyy-MM-dd") ?? "Current"}")
                            .FontSize(9);
                    });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(30);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        AddHeader(header, "#");
                        AddHeader(header, "Disposal Date");
                        AddHeader(header, "Method");
                        AddHeader(header, "Scope");
                        AddHeader(header, "Percentage");
                        AddHeader(header, "Original Cost");
                        AddHeader(header, "Accum. Dep.");
                        AddHeader(header, "Accum. Imp.");
                        AddHeader(header, "Net Book Value");
                        AddHeader(header, "Proceeds");
                        AddHeader(header, "Costs");
                        AddHeader(header, "Gain / Loss");
                    });

                    for (var i = 0; i < disposals.Count; i++)
                    {
                        var disposal = disposals[i];

                        AddCell(table, (i + 1).ToString());
                        AddCell(table, disposal.DisposalDate.ToString("yyyy-MM-dd"));
                        AddCell(table, disposal.DisposalMethod.ToString());
                        AddCell(table, disposal.DisposalScope.ToString());
                        AddCell(table, $"{disposal.DisposalPercentage:N2}%");
                        AddCell(table, disposal.OriginalCost.ToString("N2"));
                        AddCell(table, disposal.AccumulatedDepreciation.ToString("N2"));
                        AddCell(table, disposal.AccumulatedImpairment.ToString("N2"));
                        AddCell(table, disposal.NetBookValue.ToString("N2"));
                        AddCell(table, disposal.DisposalProceeds.ToString("N2"));
                        AddCell(table, disposal.DisposalCosts.ToString("N2"));
                        AddCell(table, disposal.GainOrLoss.ToString("N2"));
                    }
                });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generated: ");
                        text.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'"));
                        text.Span(" | Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    private static void AddHeader(TableCellDescriptor header, string text)
    {
        header.Cell()
            .Background(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text)
            .Bold();
    }

    private static void AddCell(TableDescriptor table, string text)
    {
        table.Cell()
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text);
    }
}
