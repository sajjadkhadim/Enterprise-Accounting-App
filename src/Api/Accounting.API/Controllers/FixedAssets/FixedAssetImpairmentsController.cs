
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Impairment.DTOs;
using Accounting.FixedAssets.Application.Impairment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[Authorize]
[ApiController]
[Route("api/fixed-assets/impairments")]
public sealed class FixedAssetImpairmentsController : ControllerBase
{
    private readonly CreateFixedAssetImpairmentService _createService;
    private readonly GetFixedAssetImpairmentService _getService;
    private readonly ListFixedAssetImpairmentsService _listService;
    private readonly SubmitFixedAssetImpairmentService _submitService;
    private readonly ApproveFixedAssetImpairmentService _approveService;
    private readonly RejectFixedAssetImpairmentService _rejectService;
    private readonly CancelFixedAssetImpairmentService _cancelService;
    private readonly GetFixedAssetImpairmentHistoryService _getHistoryService;
    private readonly ConfigureFixedAssetImpairmentAccountsService _configureAccountsService;
    private readonly CreateFixedAssetImpairmentJournalService _createImpairmentJournalService;
    private readonly PostFixedAssetImpairmentService _postImpairmentService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetImpairmentsController(
        CreateFixedAssetImpairmentService createService,
        GetFixedAssetImpairmentService getService,
        ListFixedAssetImpairmentsService listService,
        SubmitFixedAssetImpairmentService submitService,
        ApproveFixedAssetImpairmentService approveService,
        RejectFixedAssetImpairmentService rejectService,
        CancelFixedAssetImpairmentService cancelService,
        GetFixedAssetImpairmentHistoryService getHistoryService,
        ConfigureFixedAssetImpairmentAccountsService configureAccountsService,
        CreateFixedAssetImpairmentJournalService createImpairmentJournalService,
        PostFixedAssetImpairmentService postImpairmentService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _listService = listService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _cancelService = cancelService;
        _getHistoryService = getHistoryService;
        _configureAccountsService = configureAccountsService;
        _createImpairmentJournalService = createImpairmentJournalService;
        _postImpairmentService = postImpairmentService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    private bool TryGetUserId(out Guid userId)
    {
        userId = Guid.Empty;
        return Guid.TryParse(
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetImpairmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _createService.ExecuteAsync(
            accountingBookId,
            userId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { accountingBookId, impairmentId = result.Id },
            result);
    }

    [HttpGet("{accountingBookId:guid}/{impairmentId:guid}")]
    public async Task<IActionResult> Get(
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        var result = await _getService.ExecuteAsync(
            accountingBookId, impairmentId, cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        var result = await _listService.ExecuteAsync(
            accountingBookId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{impairmentId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");
        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _submitService.ExecuteAsync(
            accountingBookId,
            impairmentId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{impairmentId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");
        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _approveService.ExecuteAsync(
            accountingBookId,
            impairmentId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{impairmentId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid accountingBookId,
        Guid impairmentId,
        [FromBody] RejectFixedAssetImpairmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");
        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _rejectService.ExecuteAsync(
            accountingBookId, impairmentId, userId, request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{impairmentId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid accountingBookId,
        Guid impairmentId,
        CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");
        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _cancelService.ExecuteAsync(
            accountingBookId, impairmentId, userId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{accountingBookId:guid}/{impairmentId:guid}/history")]
    public async Task<IActionResult> GetHistory(
    Guid accountingBookId,
    Guid impairmentId,
    CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        var result = await _getHistoryService.ExecuteAsync(
            accountingBookId,
            impairmentId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{accountingBookId:guid}/accounts")]
    public async Task<IActionResult> ConfigureAccounts(
    Guid accountingBookId,
    ConfigureFixedAssetImpairmentAccountsRequest request,
    CancellationToken cancellationToken)
    {
        if (!HasContext())
            return BadRequest("A tenant and company must be selected.");

        await _configureAccountsService.ExecuteAsync(
            accountingBookId,
            request,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{impairmentId:guid}/journal")]
    public async Task<IActionResult> CreateJournal(
        Guid impairmentId,
        [FromQuery] Guid accountingBookId,
        [FromQuery] string currencyCode,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(
                out var tenantId,
                out var companyId,
                out var userId))
            return BadRequest(
                "A tenant and company must be selected.");

        var journalId = await _createImpairmentJournalService.ExecuteAsync(
            impairmentId,
            tenantId,
            companyId,
            accountingBookId,
            userId,
            currencyCode,
            cancellationToken);

        return Ok(new { journalEntryId = journalId });
    }

    [HttpPost("{impairmentId:guid}/post")]
    public async Task<IActionResult> Post(
    Guid impairmentId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        await _postImpairmentService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            impairmentId,
            userId,
            cancellationToken);

        return NoContent();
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
    private bool HasContext()
    {
        return _tenantContext.HasTenant && _companyContext.HasCompany;
    }
}
