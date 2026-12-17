
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.GoodsReceipts.DTOs;
using Accounting.Inventory.Application.GoodsReceipts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/goods-receipts")]
public sealed class GoodsReceiptsController : ControllerBase
{
    private readonly IGoodsReceiptService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public GoodsReceiptsController(
        IGoodsReceiptService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateGoodsReceiptRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { receiptId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{receiptId:guid}")]
    public async Task<IActionResult> GetById(
        Guid receiptId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, receiptId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{receiptId:guid}/post")]
    public async Task<IActionResult> Post(
    Guid receiptId,
    [FromBody] PostGoodsReceiptRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        if (request.AccountingBookId == Guid.Empty)
            return BadRequest("Accounting book ID is required.");

        if (!TryGetUser(out var userId))
            return Unauthorized("A valid authenticated user ID is required.");
            
        await _service.PostAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            receiptId,
            userId,
            cancellationToken);

        return NoContent();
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

    private bool TryGetUser(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}
