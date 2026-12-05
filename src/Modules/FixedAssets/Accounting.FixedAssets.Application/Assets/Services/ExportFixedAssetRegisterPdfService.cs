
using Accounting.FixedAssets.Application.Assets.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Assets.Services;

public sealed class ExportFixedAssetRegisterPdfService
{
    private readonly GetFixedAssetRegisterService _registerService;

    public ExportFixedAssetRegisterPdfService(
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

        const int pageSize = 200;

        var firstPage = await _registerService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            query with { Page = 1, PageSize = pageSize },
            cancellationToken);

        var items = firstPage.Items.ToList();

        for (var page = 2; page <= firstPage.TotalPages; page++)
        {
            var result = await _registerService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                query with { Page = page, PageSize = pageSize },
                cancellationToken);

            items.AddRange(result.Items);
        }

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header().Column(header =>
                {
                    header.Item().Text("FIXED ASSET REGISTER")
                        .FontSize(18)
                        .Bold();

                    header.Item().Text(
                        $"Accounting Book: {accountingBookId}");

                    header.Item().Text(
                        $"Report Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");

                    header.Item().PaddingBottom(10).LineHorizontal(1);
                });

                page.Content().Column(content =>
                {
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.6f);
                            columns.RelativeColumn(1.3f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("Asset Code").Bold();
                            header.Cell().Element(HeaderStyle).Text("Asset Name").Bold();
                            header.Cell().Element(HeaderStyle).Text("Category").Bold();
                            header.Cell().Element(HeaderStyle).Text("Acquisition Date").Bold();
                            header.Cell().Element(HeaderStyle).Text("Cost").Bold();
                            header.Cell().Element(HeaderStyle).Text("Accum. Depreciation").Bold();
                            header.Cell().Element(HeaderStyle).Text("Impairment").Bold();
                            header.Cell().Element(HeaderStyle).Text("Net Book Value").Bold();
                        });

                        foreach (var item in items)
                        {
                            AddCell(table, item.AssetCode);
                            AddCell(table, item.Name);
                            AddCell(table, item.CategoryName);
                            AddCell(table, item.AcquisitionDate.ToString("yyyy-MM-dd"));
                            AddCell(table, $"{item.CurrencyCode} {item.AcquisitionCost:N2}");
                            AddCell(table, $"{item.CurrencyCode} {item.AccumulatedDepreciation:N2}");
                            AddCell(table, $"{item.CurrencyCode} {item.AccumulatedImpairment:N2}");
                            AddCell(table, $"{item.CurrencyCode} {item.NetBookValue:N2}");
                        }
                    });

                    content.Item().PaddingTop(15).Text("Currency Summary")
                        .FontSize(12)
                        .Bold();

                    foreach (var group in items.GroupBy(x => x.CurrencyCode)
                                 .OrderBy(x => x.Key))
                    {
                        content.Item().PaddingTop(5).Text(
                            $"{group.Key} | Assets: {group.Count()} | " +
                            $"Acquisition Cost: {group.Sum(x => x.AcquisitionCost):N2} | " +
                            $"Accumulated Depreciation: {group.Sum(x => x.AccumulatedDepreciation):N2} | " +
                            $"Impairment: {group.Sum(x => x.AccumulatedImpairment):N2} | " +
                            $"Revaluation: {group.Sum(x => x.RevaluationAdjustment):N2} | " +
                            $"Net Book Value: {group.Sum(x => x.NetBookValue):N2}");
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static IContainer HeaderStyle(IContainer container)
    {
        return container
            .Background(Colors.Grey.Lighten2)
            .Padding(4);
    }
    private static void AddHeader(
        TableDescriptor table,
        string text)
    {
        table.Cell()
            .Element(container => container
                .Background(Colors.Grey.Lighten2)
                .Padding(4))
            .Text(text)
            .Bold();
    }

    private static void AddCell(
        TableDescriptor table,
        string text)
    {
        table.Cell()
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text);
    }
}
