
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Inventory.DTOs;
using Accounting.FixedAssets.Application.Inventory.Services;
using Accounting.FixedAssets.Domain.Inventory.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/barcodes")]
public sealed class FixedAssetBarcodesController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IFixedAssetBarcodeRepository _barcodeRepository;
    private readonly CreateFixedAssetBarcodeService _createService;
    private readonly GetFixedAssetBarcodesService _getService;
    private readonly DeactivateFixedAssetBarcodeService _deactivateService;
    private readonly GenerateFixedAssetBarcodeImageService _imageService;
    private readonly GenerateFixedAssetBarcodeLabelService _labelService;
    private readonly ScanFixedAssetBarcodeService _scanService;
    private readonly GetFixedAssetBarcodeScanHistoryService _scanHistoryService;

    public FixedAssetBarcodesController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IFixedAssetBarcodeRepository barcodeRepository,
        CreateFixedAssetBarcodeService createService,
        GetFixedAssetBarcodesService getService,
        DeactivateFixedAssetBarcodeService deactivateService,
        GenerateFixedAssetBarcodeImageService imageService,
        GenerateFixedAssetBarcodeLabelService labelService,
        ScanFixedAssetBarcodeService scanService,
        GetFixedAssetBarcodeScanHistoryService scanHistoryService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _barcodeRepository = barcodeRepository;
        _createService = createService;
        _getService = getService;
        _deactivateService = deactivateService;
        _imageService = imageService;
        _labelService = labelService;
        _scanService = scanService;
        _scanHistoryService = scanHistoryService;

    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateFixedAssetBarcodeRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var barcode = await _createService.CreateAsync(
                tenantId,
                companyId,
                request.FixedAssetId,
                request.BarcodeType,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetByAsset),
                new { fixedAssetId = request.FixedAssetId },
                barcode);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("asset/{fixedAssetId:guid}")]
    public async Task<IActionResult> GetByAsset(
        Guid fixedAssetId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var barcodes = await _getService.GetByAssetAsync(
            tenantId,
            companyId,
            fixedAssetId,
            cancellationToken);

        return Ok(barcodes);
    }

    [HttpPost("{barcodeId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid barcodeId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _deactivateService.DeactivateAsync(
                tenantId,
                companyId,
                barcodeId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Fixed asset barcode was not found.");
        }
    }

    [HttpGet("{barcodeId:guid}/image")]
    public async Task<IActionResult> GetImage(
        Guid barcodeId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var image = await _imageService.GenerateAsync(
                tenantId,
                companyId,
                barcodeId,
                cancellationToken);

            return Ok(new { image });
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Active fixed asset barcode was not found.");
        }
    }

    [HttpGet("{barcodeId:guid}/label")]
    public async Task<IActionResult> GetLabel(
        Guid barcodeId,
        [FromQuery] string companyName,
        [FromQuery] string assetNumber,
        [FromQuery] string assetDescription,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var barcode = await _barcodeRepository.GetByIdAsync(
                tenantId,
                companyId,
                barcodeId,
                cancellationToken);

            if (barcode is null || !barcode.IsActive)
                return NotFound("Active fixed asset barcode was not found.");

            var image = await _imageService.GenerateAsync(
                tenantId,
                companyId,
                barcodeId,
                cancellationToken);

            var label = _labelService.Generate(
                companyName,
                assetNumber,
                assetDescription,
                barcode.BarcodeValue,
                image);

            return File(
                label,
                "application/pdf",
                $"asset-barcode-{barcodeId}.pdf");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("scan")]
    public async Task<IActionResult> Scan(
    [FromBody] ScanFixedAssetBarcodeRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _scanService.ScanAsync(
                tenantId,
                companyId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Active asset barcode was not found.");
        }
    }

    [HttpGet("asset/{fixedAssetId:guid}/scan-history")]
    public async Task<IActionResult> GetScanHistory(
    Guid fixedAssetId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var history = await _scanHistoryService.GetByAssetAsync(
            tenantId,
            companyId,
            fixedAssetId,
            cancellationToken);

        return Ok(history);
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return true;
    }
}
