using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.PurchaseOrders.DTOs;
using Accounting.Purchasing.Application.PurchaseOrders.Interfaces;
using Accounting.Purchasing.Domain.PurchaseOrders.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/purchase-orders")]
[Authorize]
public sealed class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public PurchaseOrdersController(
        IPurchaseOrderService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("User identity is missing.");

        var result = await _service.CreateAsync(
            tenantId, companyId, userId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { purchaseOrderId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? supplierId,
        [FromQuery] PurchaseOrderStatus? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.SearchAsync(
            tenantId, companyId, supplierId, status,
            search, page, pageSize, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{purchaseOrderId:guid}")]
    public async Task<IActionResult> GetById(
        Guid purchaseOrderId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, purchaseOrderId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{purchaseOrderId:guid}/submit")]
    public Task<IActionResult> Submit(
        Guid purchaseOrderId,
        CancellationToken cancellationToken) =>
        UpdateAsync(
            purchaseOrderId,
            (tenantId, companyId) => _service.SubmitAsync(
                tenantId, companyId, purchaseOrderId, cancellationToken));

   
    [HttpPatch("{purchaseOrderId:guid}/send-to-supplier")]
    public Task<IActionResult> SendToSupplier(
        Guid purchaseOrderId,
        CancellationToken cancellationToken) =>
        UpdateAsync(
            purchaseOrderId,
            (tenantId, companyId) => _service.MarkSentToSupplierAsync(
                tenantId, companyId, purchaseOrderId, cancellationToken));

    [HttpPatch("{purchaseOrderId:guid}/cancel")]
    public Task<IActionResult> Cancel(
        Guid purchaseOrderId,
        CancellationToken cancellationToken) =>
        UpdateAsync(
            purchaseOrderId,
            (tenantId, companyId) => _service.CancelAsync(
                tenantId, companyId, purchaseOrderId, cancellationToken));

    private async Task<IActionResult> UpdateAsync(
        Guid purchaseOrderId,
        Func<Guid, Guid, Task<PurchaseOrderResponse>> action)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await action(tenantId, companyId);
            return Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    private bool TryGetContext(out Guid tenantId, out Guid companyId)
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

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdValue, out userId)
               && userId != Guid.Empty;
    }
}