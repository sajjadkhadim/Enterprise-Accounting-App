
using System.Text;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using ZXing;
using ZXing.Common;

namespace Accounting.FixedAssets.Application.Inventory.Services;

public sealed class GenerateFixedAssetBarcodeImageService
{
    private readonly IFixedAssetBarcodeRepository _barcodeRepository;

    public GenerateFixedAssetBarcodeImageService(
        IFixedAssetBarcodeRepository barcodeRepository)
    {
        _barcodeRepository = barcodeRepository;
    }

    public async Task<string> GenerateAsync(
        Guid tenantId,
        Guid companyId,
        Guid barcodeId,
        CancellationToken cancellationToken = default)
    {
        var barcode = await _barcodeRepository.GetByIdAsync(
            tenantId,
            companyId,
            barcodeId,
            cancellationToken);

        if (barcode is null || !barcode.IsActive)
            throw new KeyNotFoundException("Active fixed asset barcode was not found.");

        var format = barcode.BarcodeType switch
        {
            "QR" => BarcodeFormat.QR_CODE,
            "CODE128" => BarcodeFormat.CODE_128,
            "EAN13" => BarcodeFormat.EAN_13,
            _ => throw new InvalidOperationException("Unsupported barcode type.")
        };

        if (format == BarcodeFormat.EAN_13 &&
            (barcode.BarcodeValue.Length != 12 &&
             barcode.BarcodeValue.Length != 13 ||
             !barcode.BarcodeValue.All(char.IsDigit)))
        {
            throw new InvalidOperationException(
                "EAN-13 requires a numeric barcode value of 12 or 13 digits.");
        }

        var width = format == BarcodeFormat.QR_CODE ? 300 : 400;
        var height = format == BarcodeFormat.QR_CODE ? 300 : 120;

        var writer = new BarcodeWriterGeneric
        {
            Format = format,
            Options = new EncodingOptions
            {
                Width = width,
                Height = height,
                Margin = 2
            }
        };

        var matrix = new MultiFormatWriter().encode(
            barcode.BarcodeValue,
            format,
            width,
            height,
            writer.Options.Hints);

        var svg = new StringBuilder();

        svg.Append(
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" " +
            $"width=\"{matrix.Width}\" height=\"{matrix.Height}\" " +
            $"viewBox=\"0 0 {matrix.Width} {matrix.Height}\">");

        svg.Append("<rect width=\"100%\" height=\"100%\" fill=\"white\"/>");
        svg.Append("<path fill=\"black\" d=\"");

        for (var y = 0; y < matrix.Height; y++)
        {
            for (var x = 0; x < matrix.Width; x++)
            {
                if (matrix[x, y])
                    svg.Append($"M{x},{y}h1v1h-1z");
            }
        }

        svg.Append("\"/></svg>");

        var base64 = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(svg.ToString()));

        return $"data:image/svg+xml;base64,{base64}";
    }
}
