
using Accounting.FixedAssets.Domain.Retirement.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Retirement.Services;

public sealed class ExportFixedAssetRetirementReportToPdfService
{
    private readonly IFixedAssetRetirementRepository _repository;

    public ExportFixedAssetRetirementReportToPdfService(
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
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty)
            throw new ArgumentException("Tenant, company, and accounting book are required.");

        if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid three-character currency code is required.");

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            throw new ArgumentException("The start date cannot be after the end date.");

        var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

        var retirements = (await _repository.GetAllAsync(
                tenantId, companyId, accountingBookId, cancellationToken))
            .Where(x => x.CurrencyCode == normalizedCurrency)
            .Where(x => !fromDate.HasValue || x.RetirementDate >= fromDate.Value)
            .Where(x => !toDate.HasValue || x.RetirementDate <= toDate.Value)
            .OrderByDescending(x => x.RetirementDate)
            .ToList();

        var totalCost = retirements.Sum(x => x.DecommissioningCost);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header()
                    .Text("Fixed Asset Retirement Report")
                    .FontSize(18)
                    .Bold();

                page.Content().Column(column =>
                {
                    column.Spacing(10);

                    column.Item().Text(
                        $"Currency: {normalizedCurrency} | " +
                        $"Period: {fromDate?.ToString("yyyy-MM-dd") ?? "All"} to " +
                        $"{toDate?.ToString("yyyy-MM-dd") ?? "All"}");

                    column.Item().Text(
                        $"Total retirements: {retirements.Count} | " +
                        $"Total decommissioning cost: {totalCost:N2} {normalizedCurrency}")
                        .Bold();

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(2.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("Date");
                            header.Cell().Element(HeaderCell).Text("Asset ID");
                            header.Cell().Element(HeaderCell).Text("Reason");
                            header.Cell().Element(HeaderCell).Text("Description");
                            header.Cell().Element(HeaderCell).Text("Cost");
                            header.Cell().Element(HeaderCell).Text("Status");
                        });

                        foreach (var item in retirements)
                        {
                            table.Cell().Element(BodyCell).Text(item.RetirementDate.ToString("yyyy-MM-dd"));
                            table.Cell().Element(BodyCell).Text(item.FixedAssetId.ToString());
                            table.Cell().Element(BodyCell).Text(item.Reason.ToString());
                            table.Cell().Element(BodyCell).Text(item.Description);
                            table.Cell().Element(BodyCell).Text(item.DecommissioningCost.ToString("N2"));
                            table.Cell().Element(BodyCell).Text(item.Status.ToString());
                        }
                    });
                });

                page.Footer()
                    .AlignRight()
                    .Text(text =>
                    {
                        text.Span("Generated: ");
                        text.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC"));
                    });
            });
        }).GeneratePdf();
    }

    private static IContainer HeaderCell(IContainer container)
    {
        return container
            .Background(Colors.Grey.Lighten2)
            .Padding(5)
            .DefaultTextStyle(x => x.Bold());
    }

    private static IContainer BodyCell(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(5);
    }
}
