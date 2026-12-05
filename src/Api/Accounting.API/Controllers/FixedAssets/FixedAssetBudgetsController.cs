
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/budgets")]
public sealed class FixedAssetBudgetsController : ControllerBase
{
    private readonly CreateFixedAssetBudgetService _createService;
    private readonly GetFixedAssetBudgetService _getService;
    private readonly SubmitFixedAssetBudgetForApprovalService _submitService;
    private readonly ApproveFixedAssetBudgetService _approveService;
    private readonly RejectFixedAssetBudgetService _rejectService;
    private readonly ReviseFixedAssetBudgetService _reviseService;
    private readonly CloseFixedAssetBudgetService _closeService;
    private readonly CancelFixedAssetBudgetService _cancelService;
    private readonly AddFixedAssetBudgetLineService _addLineService;
    private readonly UpdateFixedAssetBudgetLineService _updateLineService;
    private readonly DeleteFixedAssetBudgetLineService _deleteLineService;

    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetBudgetsController(
        CreateFixedAssetBudgetService createService,
        GetFixedAssetBudgetService getService,
        SubmitFixedAssetBudgetForApprovalService submitService,
        ApproveFixedAssetBudgetService approveService,
        RejectFixedAssetBudgetService rejectService,
        ReviseFixedAssetBudgetService reviseService,
        CloseFixedAssetBudgetService closeService,
        CancelFixedAssetBudgetService cancelService,
        AddFixedAssetBudgetLineService addLineService,
        UpdateFixedAssetBudgetLineService updateLineService,
        DeleteFixedAssetBudgetLineService deleteLineService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _reviseService = reviseService;
        _closeService = closeService;
        _cancelService = cancelService;
        _addLineService = addLineService;
        _updateLineService = updateLineService;
        _deleteLineService = deleteLineService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetBudgetRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _createService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                userId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { accountingBookId, budgetId = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("{accountingBookId:guid}/{budgetId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid budgetId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _getService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                budgetId,
                cancellationToken);

            return result is null ? NotFound() : Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/submit-for-approval")]
    public Task<IActionResult> SubmitForApproval(
        Guid accountingBookId, Guid budgetId,
        CancellationToken cancellationToken)
    {
        return ExecuteStatusActionAsync(
            () => _submitService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, cancellationToken));
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/approve")]
    public Task<IActionResult> Approve(
        Guid accountingBookId, Guid budgetId,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Task.FromResult<IActionResult>(Unauthorized());

        return ExecuteStatusActionAsync(
            () => _approveService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, userId, cancellationToken));
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/reject")]
    public Task<IActionResult> Reject(
        Guid accountingBookId, Guid budgetId,
        CancellationToken cancellationToken)
    {
        return ExecuteStatusActionAsync(
            () => _rejectService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, cancellationToken));
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/revise")]
    public Task<IActionResult> Revise(
        Guid accountingBookId, Guid budgetId,
        CancellationToken cancellationToken)
    {
        return ExecuteStatusActionAsync(
            () => _reviseService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, cancellationToken));
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/close")]
    public Task<IActionResult> Close(
        Guid accountingBookId, Guid budgetId,
        CancellationToken cancellationToken)
    {
        return ExecuteStatusActionAsync(
            () => _closeService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, cancellationToken));
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/cancel")]
    public Task<IActionResult> Cancel(
        Guid accountingBookId, Guid budgetId,
        CancellationToken cancellationToken)
    {
        return ExecuteStatusActionAsync(
            () => _cancelService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, cancellationToken));
    }

    [HttpPost("{accountingBookId:guid}/{budgetId:guid}/lines")]
    public async Task<IActionResult> AddLine(
        Guid accountingBookId,
        Guid budgetId,
        [FromBody] AddFixedAssetBudgetLineRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _addLineService.ExecuteAsync(
                TenantId,
                CompanyId,
                accountingBookId,
                budgetId,
                request,
                cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{accountingBookId:guid}/{budgetId:guid}/lines/{lineId:guid}")]
    public async Task<IActionResult> UpdateLine(
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        [FromBody] UpdateFixedAssetBudgetLineRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _updateLineService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, lineId, request, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{accountingBookId:guid}/{budgetId:guid}/lines/{lineId:guid}")]
    public async Task<IActionResult> DeleteLine(
        Guid accountingBookId,
        Guid budgetId,
        Guid lineId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _deleteLineService.ExecuteAsync(
                TenantId, CompanyId, accountingBookId,
                budgetId, lineId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private async Task<IActionResult> ExecuteStatusActionAsync(
        Func<Task> action)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await action();
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private bool HasContext() =>
        _tenantContext.HasTenant && _companyContext.HasCompany;

    private Guid TenantId => _tenantContext.TenantId!.Value;

    private Guid CompanyId => _companyContext.CompanyId!.Value;
}
