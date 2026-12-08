
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Depreciation.Services;

public sealed class ExportFixedAssetDepreciationVariancePdfService
{
    private readonly GetFixedAssetDepreciationVarianceService _reportService;

    public ExportFixedAssetDepreciationVariancePdfService(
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

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("Fixed Asset Depreciation Variance Report")
                            .FontSize(18)
                            .Bold();

                        column.Item()
                            .Text(
                                $"Period: {report.PeriodStartDate:yyyy-MM-dd} to {report.PeriodEndDate:yyyy-MM-dd}")
                            .FontSize(10);
                    });

                page.Content()
                    .PaddingVertical(15)
                    .Column(column =>
                    {
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text(
                                $"Total Assets: {report.TotalAssets}");

                            row.RelativeItem().Text(
                                $"Forecast: {report.TotalForecastDepreciation:N2}");

                            row.RelativeItem().Text(
                                $"Actual: {report.TotalActualDepreciation:N2}");

                            row.RelativeItem().Text(
                                $"Variance: {report.TotalVariance:N2}");
                        });

                        column.Item().PaddingTop(8).Row(row =>
                        {
                            row.RelativeItem().Text(
                                $"Fully Posted: {report.FullyPostedAssets}");

                            row.RelativeItem().Text(
                                $"Partially Posted: {report.PartiallyPostedAssets}");

                            row.RelativeItem().Text(
                                $"Not Posted: {report.NotPostedAssets}");
                        });

                        column.Item().PaddingTop(15).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(65);
                                columns.RelativeColumn(2);
                                columns.ConstantColumn(45);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.ConstantColumn(55);
                            });

                            table.Header(header =>
                            {
                                HeaderCell(header, "Asset Code");
                                HeaderCell(header, "Asset Name");
                                HeaderCell(header, "Currency");
                                HeaderCell(header, "Forecast");
                                HeaderCell(header, "Actual");
                                HeaderCell(header, "Variance");
                                HeaderCell(header, "Variance %");
                                HeaderCell(header, "Posted");
                            });

                            foreach (var item in report.Items)
                            {
                                BodyCell(table, item.AssetCode);
                                BodyCell(table, item.AssetName);
                                BodyCell(table, item.CurrencyCode);
                                BodyCell(table, item.ForecastDepreciation.ToString("N2"));
                                BodyCell(table, item.ActualDepreciation.ToString("N2"));
                                BodyCell(table, item.Variance.ToString("N2"));
                                BodyCell(table, $"{item.VariancePercentage:N2}%");
                                BodyCell(table, item.IsFullyPosted ? "Yes" : "No");
                            }
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generated on ");
                        text.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm UTC"));
                        text.Span(" | Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        });

        var pdfBytes = document.GeneratePdf();

        var fileName =
            $"fixed-asset-depreciation-variance-{report.PeriodStartDate:yyyyMMdd}-{report.PeriodEndDate:yyyyMMdd}.pdf";

        return new ExportFixedAssetDepreciationVarianceResponse(
            pdfBytes,
            fileName,
            "application/pdf");
    }

    private static void HeaderCell(
        TableCellDescriptor header,
        string text)
    {
        header.Cell()
            .Background(Colors.Grey.Lighten2)
            .Padding(5)
            .Text(text)
            .Bold();
    }

    private static void BodyCell(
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
