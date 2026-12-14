
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class GenerateFixedAssetBarcodeLabelService
{
    public byte[] Generate(
        string companyName,
        string assetNumber,
        string assetDescription,
        string barcodeValue,
        string barcodeImageDataUri)
    {
        if (string.IsNullOrWhiteSpace(assetNumber))
            throw new ArgumentException("Asset number is required.");

        if (string.IsNullOrWhiteSpace(barcodeValue))
            throw new ArgumentException("Barcode value is required.");

        if (string.IsNullOrWhiteSpace(barcodeImageDataUri) ||
            !barcodeImageDataUri.StartsWith(
                "data:image/svg+xml;base64,",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("A valid SVG barcode image is required.");
        }

        var base64 = barcodeImageDataUri[
            "data:image/svg+xml;base64,".Length..];

        var svgContent = System.Text.Encoding.UTF8.GetString(
            Convert.FromBase64String(base64));

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(100, 70, Unit.Millimetre);
                page.Margin(5, Unit.Millimetre);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Content().Column(column =>
                {
                    column.Spacing(4);

                    column.Item()
                        .AlignCenter()
                        .Text(companyName ?? string.Empty)
                        .Bold()
                        .FontSize(11);

                    column.Item()
                        .Text($"Asset No: {assetNumber}")
                        .Bold()
                        .FontSize(10);

                    column.Item()
                        .Text(assetDescription ?? string.Empty)
                        .FontSize(8);

                    column.Item()
                        .AlignCenter()
                        .Height(30, Unit.Millimetre)
                        .Svg(svgContent)
                        .FitArea();

                    column.Item()
                        .AlignCenter()
                        .Text(barcodeValue)
                        .Bold()
                        .FontSize(8);
                });
            });
        }).GeneratePdf();
    }
}
