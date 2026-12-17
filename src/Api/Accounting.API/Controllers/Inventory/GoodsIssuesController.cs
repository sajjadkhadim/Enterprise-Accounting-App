
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.GoodsIssues.DTOs;
using Accounting.Inventory.Application.GoodsIssues.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/goods-issues")]
public class GoodsIssuesController : ControllerBase
{
    private readonly IGoodsIssueService _issueService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public GoodsIssuesController(
        IGoodsIssueService issueService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _issueService = issueService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    private bool TryGetContext(
           out Guid tenantId,
           out Guid companyId,
           out Guid userId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;
        userId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateGoodsIssueRequest request,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _issueService.CreateAsync(
                tenantId, companyId, request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { issueId = result.Id },
                result);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException ||
            ex is ArgumentException)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _issueService.GetAllAsync(
            tenantId, companyId, ct);

        return Ok(result);
    }

    [HttpGet("{issueId:guid}")]
    public async Task<IActionResult> GetById(
        Guid issueId,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _issueService.GetByIdAsync(
            tenantId, companyId, issueId, ct);

        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("{issueId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid issueId,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _issueService.PostAsync(
                tenantId, companyId, issueId, userId, ct);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex) when (
            ex is InvalidOperationException ||
            ex is ArgumentException)
        {
            return BadRequest(ex.Message);
        }
    }
}
