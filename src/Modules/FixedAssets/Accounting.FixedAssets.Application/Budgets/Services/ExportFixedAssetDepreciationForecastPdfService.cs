
using Accounting.FixedAssets.Application.Budgets.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Budgets.Services;

public sealed class ExportFixedAssetDepreciationForecastPdfService
{
    public byte[] Execute(
        FixedAssetDepreciationForecastResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("FIXED ASSET DEPRECIATION FORECAST")
                            .FontSize(16)
                            .Bold();

                        column.Item()
                            .PaddingTop(5)
                            .Text(
                                $"Forecast Period: {response.StartDate:dd MMM yyyy} - {response.EndDate:dd MMM yyyy}")
                            .FontSize(10);

                        column.Item()
                            .Text($"Currency: {response.CurrencyCode}")
                            .FontSize(9);

                        column.Item()
                            .PaddingTop(8)
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Medium);
                    });

                page.Content()
                    .PaddingVertical(12)
                    .Column(column =>
                    {
                        column.Spacing(12);

                        column.Item()
                            .Text("Forecast Summary")
                            .FontSize(12)
                            .Bold();

                        column.Item()
                            .Text(
                                $"Total Forecast Depreciation: {response.TotalForecastDepreciation:N2} {response.CurrencyCode}")
                            .FontSize(11)
                            .Bold();

                        column.Item()
                            .Text("Period Summary")
                            .FontSize(11)
                            .Bold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                HeaderCell(header, "Period Start");
                                HeaderCell(header, "Period End");
                                HeaderCell(header, "Depreciation");
                                HeaderCell(header, "Assets");
                            });

                            foreach (var period in response.PeriodSummaries)
                            {
                                BodyCell(table, period.PeriodStartDate.ToString("dd MMM yyyy"));
                                BodyCell(table, period.PeriodEndDate.ToString("dd MMM yyyy"));
                                BodyCell(table, $"{period.TotalForecastDepreciation:N2} {period.CurrencyCode}");
                                BodyCell(table, period.AssetCount.ToString());
                            }
                        });

                        column.Item()
                            .Text("Asset-Level Forecast Details")
                            .FontSize(11)
                            .Bold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1.2f);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.2f);
                                columns.RelativeColumn(1.1f);
                                columns.RelativeColumn(1.4f);
                                columns.RelativeColumn(1.4f);
                                columns.RelativeColumn(1.4f);
                            });

                            table.Header(header =>
                            {
                                HeaderCell(header, "Asset Code");
                                HeaderCell(header, "Asset Name");
                                HeaderCell(header, "Category");
                                HeaderCell(header, "Method");
                                HeaderCell(header, "Period");
                                HeaderCell(header, "Opening NBV");
                                HeaderCell(header, "Depreciation");
                                HeaderCell(header, "Closing NBV");
                            });

                            foreach (var line in response.Lines)
                            {
                                BodyCell(table, line.AssetCode);
                                BodyCell(table, line.AssetName);
                                BodyCell(table, line.CategoryName);
                                BodyCell(table, line.DepreciationMethod);
                                BodyCell(
                                    table,
                                    $"{line.PeriodStartDate:dd/MM/yy} - {line.PeriodEndDate:dd/MM/yy}");

                                BodyCell(
                                    table,
                                    line.OpeningNetBookValue.ToString("N2"));

                                BodyCell(
                                    table,
                                    line.ForecastDepreciation.ToString("N2"));

                                BodyCell(
                                    table,
                                    line.ClosingNetBookValue.ToString("N2"));
                            }
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generated on ");
                        text.Span(DateTime.UtcNow.ToString("dd MMM yyyy HH:mm"));
                        text.Span(" UTC | Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        }).GeneratePdf();
    }

    private static void HeaderCell(
        TableCellDescriptor header,
        string text)
    {
        header.Cell()
            .Element(cell => cell
                .Background(Colors.Grey.Lighten2)
                .Border(0.5f)
                .BorderColor(Colors.Grey.Medium)
                .Padding(4))
            .Text(text)
            .Bold()
            .FontSize(8);
    }

    private static void BodyCell(
        TableDescriptor table,
        string text)
    {
        table.Cell()
            .Element(cell => cell
                .BorderBottom(0.5f)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(4))
            .Text(text)
            .FontSize(7);
    }
}
