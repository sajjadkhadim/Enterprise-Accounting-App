
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Application.Statements.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/statements")]
public sealed class BankStatementReviewsController : ControllerBase
{
    private readonly AssignBankStatementReviewerService _assignService;
    private readonly SubmitBankStatementForApprovalService _submitService;
    private readonly ApproveBankStatementReviewService _approveService;
    private readonly RejectBankStatementReviewService _rejectService;
    private readonly BankStatementReviewInquiryService _inquiryService;

    public BankStatementReviewsController(
        AssignBankStatementReviewerService assignService,
        SubmitBankStatementForApprovalService submitService,
        ApproveBankStatementReviewService approveService,
        RejectBankStatementReviewService rejectService,
        BankStatementReviewInquiryService inquiryService)
    {
        _assignService = assignService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _inquiryService = inquiryService;
    }

    [HttpPost("{statementId:guid}/review/assign")]
    public async Task<ActionResult<BankStatementReviewResponse>> AssignReviewer(
        Guid statementId,
        AssignBankStatementReviewerRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Forbid();

        var result = await _assignService.ExecuteAsync(
            statementId, request, userId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/review/submit")]
    public async Task<ActionResult<BankStatementReviewResponse>> Submit(
        Guid statementId,
        SubmitBankStatementForApprovalRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Forbid();

        var result = await _submitService.ExecuteAsync(
            statementId, request, userId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/review/approve")]
    public async Task<ActionResult<BankStatementReviewResponse>> Approve(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Forbid();

        var result = await _approveService.ExecuteAsync(
            statementId, userId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/review/reject")]
    public async Task<ActionResult<BankStatementReviewResponse>> Reject(
        Guid statementId,
        RejectBankStatementReviewRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Forbid();

        var result = await _rejectService.ExecuteAsync(
            statementId, request, userId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{statementId:guid}/review")]
    public async Task<ActionResult<BankStatementReviewResponse>> GetReview(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        var result = await _inquiryService.GetByStatementIdAsync(
            statementId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{statementId:guid}/review/history")]
    public async Task<ActionResult<IReadOnlyList<BankStatementReviewHistoryResponse>>>
        GetHistory(
            Guid statementId,
            CancellationToken cancellationToken)
    {
        var result = await _inquiryService.GetHistoryAsync(
            statementId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("reviews/pending")]
    public async Task<ActionResult<IReadOnlyList<BankStatementReviewResponse>>>
        GetPendingApproval(
            [FromQuery] Guid accountingBookId,
            CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Forbid();

        var result = await _inquiryService.GetPendingApprovalAsync(
            accountingBookId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var userIdValue =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdValue, out userId);
    }
}
