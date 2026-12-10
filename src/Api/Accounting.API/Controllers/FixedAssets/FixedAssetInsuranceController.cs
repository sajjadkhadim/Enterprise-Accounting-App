
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Insurance.DTOs;
using Accounting.FixedAssets.Application.Insurance.Interfaces;
using Accounting.FixedAssets.Application.Insurance.Services;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/insurance")]
public sealed class FixedAssetInsuranceController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly CreateInsurancePolicyService _createPolicy;
    private readonly ActivateInsurancePolicyService _activatePolicy;
    private readonly CancelInsurancePolicyService _cancelPolicy;
    private readonly RenewInsurancePolicyService _renewPolicy;
    private readonly AddInsuranceAssetCoverageService _addCoverage;
    private readonly UpdateInsuranceAssetCoverageService _updateCoverage;
    private readonly RemoveInsuranceAssetCoverageService _removeCoverage;
    private readonly CreateInsuranceClaimService _createClaim;
    private readonly SubmitInsuranceClaimService _submitClaim;
    private readonly StartInsuranceClaimReviewService _startClaimReview;
    private readonly ApproveInsuranceClaimService _approveClaim;
    private readonly RejectInsuranceClaimService _rejectClaim;
    private readonly SettleInsuranceClaimService _settleClaim;
    private readonly RecordInsurancePremiumPaymentService _recordPremiumPayment;
    private readonly GetInsuranceExpiryReportService _expiryReport;
    private readonly GetInsurancePolicyStatusReportService _statusReport;
    private readonly ExpireInsurancePoliciesService _expirePolicies;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly GetInsuranceCoverageReportService _coverageReportService;
    private readonly ConfigureInsuranceSettingsService _configureInsuranceSettingsService;
    private readonly GetInsurancePremiumExpenseReportService _premiumExpenseReport;
    private readonly GetInsuranceClaimsReportService _claimsReport;
    private readonly GetInsurancePolicyRenewalHistoryService _renewalHistoryReport;
    private readonly IInsuranceNotificationSettingsService _notificationSettingsService;
    private readonly IInsuranceRenewalReminderService _renewalReminderService;

    public FixedAssetInsuranceController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        CreateInsurancePolicyService createPolicy,
        ActivateInsurancePolicyService activatePolicy,
        CancelInsurancePolicyService cancelPolicy,
        RenewInsurancePolicyService renewPolicy,
        AddInsuranceAssetCoverageService addCoverage,
        UpdateInsuranceAssetCoverageService updateCoverage,
        RemoveInsuranceAssetCoverageService removeCoverage,
        CreateInsuranceClaimService createClaim,
        SubmitInsuranceClaimService submitClaim,
        StartInsuranceClaimReviewService startClaimReview,
        ApproveInsuranceClaimService approveClaim,
        RejectInsuranceClaimService rejectClaim,
        SettleInsuranceClaimService settleClaim,
        RecordInsurancePremiumPaymentService recordPremiumPayment,
        GetInsuranceExpiryReportService expiryReport,
        GetInsurancePolicyStatusReportService statusReport,
        ExpireInsurancePoliciesService expirePolicies,
        GetInsuranceCoverageReportService coverageReportService,
        ConfigureInsuranceSettingsService configureInsuranceSettingsService,
        GetInsurancePremiumExpenseReportService premiumExpenseReport,
        GetInsuranceClaimsReportService claimsReport,
        GetInsurancePolicyRenewalHistoryService renewalHistoryReport,
        IInsuranceNotificationSettingsService notificationSettingsService,
        IInsuranceRenewalReminderService renewalReminderService,
        IFixedAssetInsuranceAuditLogRepository auditRepository)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _createPolicy = createPolicy;
        _activatePolicy = activatePolicy;
        _cancelPolicy = cancelPolicy;
        _renewPolicy = renewPolicy;
        _addCoverage = addCoverage;
        _updateCoverage = updateCoverage;
        _removeCoverage = removeCoverage;
        _createClaim = createClaim;
        _submitClaim = submitClaim;
        _startClaimReview = startClaimReview;
        _approveClaim = approveClaim;
        _rejectClaim = rejectClaim;
        _settleClaim = settleClaim;
        _recordPremiumPayment = recordPremiumPayment;
        _expiryReport = expiryReport;
        _statusReport = statusReport;
        _expirePolicies = expirePolicies;
        _coverageReportService = coverageReportService;
        _configureInsuranceSettingsService = configureInsuranceSettingsService;
        _premiumExpenseReport = premiumExpenseReport;
        _claimsReport = claimsReport;
        _renewalHistoryReport = renewalHistoryReport;
        _notificationSettingsService = notificationSettingsService;
        _renewalReminderService = renewalReminderService;
        _auditRepository = auditRepository;
    }

    [HttpPost("policies")]
    public async Task<IActionResult> CreatePolicy(
        [FromBody] CreateInsurancePolicyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized("A valid tenant, company, and user context is required.");

        var policyId = await _createPolicy.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, userId,
            request.PolicyNumber, request.InsurerName, request.InsurerContact,
            request.CoverageType, request.PolicyStartDate, request.PolicyEndDate,
            request.CoverageAmount, request.PremiumAmount, request.CurrencyCode,
            request.Description, cancellationToken);

        return Ok(new { policyId });
    }

    [HttpPost("policies/{policyId:guid}/activate")]
    public async Task<IActionResult> ActivatePolicy(
        Guid policyId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _activatePolicy.ExecuteAsync(
            tenantId, companyId, accountingBookId, policyId, userId, cancellationToken);

        return NoContent();
    }

    [HttpPost("policies/{policyId:guid}/cancel")]
    public async Task<IActionResult> CancelPolicy(
        Guid policyId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _cancelPolicy.ExecuteAsync(
            tenantId, companyId, accountingBookId, policyId, userId, cancellationToken);

        return NoContent();
    }

    [HttpPost("policies/{policyId:guid}/renew")]
    public async Task<IActionResult> RenewPolicy(
        Guid policyId,
        [FromBody] RenewInsurancePolicyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var renewedPolicyId = await _renewPolicy.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, policyId,
            request.NewPolicyNumber, request.NewStartDate, request.NewEndDate,
            request.NewCoverageAmount, request.NewPremiumAmount, userId,
            cancellationToken);

        return Ok(new { policyId = renewedPolicyId });
    }

    [HttpPost("policies/{policyId:guid}/coverage")]
    public async Task<IActionResult> AddCoverage(
        Guid policyId,
        [FromBody] AddInsuranceCoverageRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var coverageId = await _addCoverage.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, policyId,
            request.FixedAssetId, userId, request.InsuredValue, cancellationToken);

        return Ok(new { coverageId });
    }

    [HttpPut("policies/{policyId:guid}/coverage/{coverageId:guid}")]
    public async Task<IActionResult> UpdateCoverage(
        Guid policyId,
        Guid coverageId,
        [FromBody] UpdateInsuranceCoverageRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _updateCoverage.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, policyId,
            coverageId, userId, request.InsuredValue, cancellationToken);

        return NoContent();
    }

    [HttpDelete("policies/{policyId:guid}/coverage/{coverageId:guid}")]
    public async Task<IActionResult> RemoveCoverage(
        Guid policyId,
        Guid coverageId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _removeCoverage.ExecuteAsync(
            tenantId, companyId, accountingBookId, policyId,
            coverageId, userId, cancellationToken);

        return NoContent();
    }

    [HttpPost("policies/{policyId:guid}/claims")]
    public async Task<IActionResult> CreateClaim(
        Guid policyId,
        [FromBody] CreateInsuranceClaimRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var claimId = await _createClaim.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, policyId,
            request.FixedAssetId, userId, request.ClaimNumber,
            request.IncidentDate, request.ClaimDate, request.IncidentDescription,
            request.ClaimedAmount, cancellationToken);

        return Ok(new { claimId });
    }

    [HttpPost("claims/{claimId:guid}/submit")]
    public async Task<IActionResult> SubmitClaim(
        Guid claimId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _submitClaim.ExecuteAsync(
            tenantId, companyId, accountingBookId, claimId, userId, cancellationToken);

        return NoContent();
    }

    [HttpPost("claims/{claimId:guid}/start-review")]
    public async Task<IActionResult> StartClaimReview(
        Guid claimId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _startClaimReview.ExecuteAsync(
            tenantId, companyId, accountingBookId, claimId, userId, cancellationToken);

        return NoContent();
    }

    [HttpPost("claims/{claimId:guid}/approve")]
    public async Task<IActionResult> ApproveClaim(
        Guid claimId,
        [FromBody] ApproveInsuranceClaimRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _approveClaim.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, claimId,
            userId, request.ApprovedAmount, request.ResolutionNotes, cancellationToken);

        return NoContent();
    }

    [HttpPost("claims/{claimId:guid}/reject")]
    public async Task<IActionResult> RejectClaim(
        Guid claimId,
        [FromBody] RejectInsuranceClaimRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _rejectClaim.ExecuteAsync(
            tenantId, companyId, request.AccountingBookId, claimId,
            userId, request.ResolutionNotes, cancellationToken);

        return NoContent();
    }

    [HttpPost("claims/{claimId:guid}/settle")]
    public async Task<IActionResult> SettleClaim(
    Guid claimId,
    [FromBody] SettleInsuranceClaimRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        await _settleClaim.ExecuteAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            claimId,
            userId,
            request.BankAccountId,
            request.SettledAmount,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("policies/{policyId:guid}/premium-payments")]
    public async Task<IActionResult> RecordPremiumPayment(
    Guid policyId,
    [FromBody] RecordInsurancePremiumPaymentRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var paymentId = await _recordPremiumPayment.ExecuteAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            policyId,
            userId,
            request.BankAccountId,
            request.PaymentDate,
            request.Amount,
            request.CurrencyCode,
            request.PaymentReference,
            request.Notes,
            cancellationToken);

        return Ok(new { paymentId });
    }

    [HttpGet("reports/expiry")]
    public async Task<IActionResult> GetExpiryReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _expiryReport.ExecuteAsync(
            tenantId, companyId, accountingBookId, fromDate, toDate, cancellationToken);

        return Ok(result);
    }

    [HttpGet("reports/status/{status}")]
    public async Task<IActionResult> GetStatusReport(
        InsurancePolicyStatus status,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _statusReport.ExecuteAsync(
            tenantId, companyId, accountingBookId, status, cancellationToken);

        return Ok(result);
    }

    [HttpPost("policies/expire")]
    public async Task<IActionResult> ExpirePolicies(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly currentDate,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var count = await _expirePolicies.ExecuteAsync(
            tenantId, companyId, accountingBookId, userId, currentDate, cancellationToken);

        return Ok(new { expiredCount = count });
    }


    [HttpGet("policies/{policyId:guid}/audit-history")]
    public async Task<IActionResult> GetPolicyAuditHistory(
        Guid policyId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _auditRepository.GetByPolicyAsync(
            tenantId,
            companyId,
            accountingBookId,
            policyId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("claims/{claimId:guid}/audit-history")]
    public async Task<IActionResult> GetClaimAuditHistory(
    Guid claimId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _auditRepository.GetByClaimAsync(
            tenantId,
            companyId,
            accountingBookId,
            claimId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("audit-history")]
    public async Task<IActionResult> GetAccountingBookAuditHistory(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _auditRepository.GetByAccountingBookAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("reports/coverage")]
    public async Task<IActionResult> GetCoverageReport(
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _coverageReportService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("settings")]
    public async Task<IActionResult> ConfigureInsuranceSettings(
        [FromBody] ConfigureInsuranceSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        await _configureInsuranceSettingsService.ExecuteAsync(
            tenantId,
            companyId,
            request.AccountingBookId,
            request.InsuranceRecoveryAccountId,
            request.InsuranceReceivableAccountId,
            request.InsurancePremiumExpenseAccountId,
            cancellationToken);

        return NoContent();
    }

    [HttpGet("reports/premium-expenses")]
    public async Task<IActionResult> GetPremiumExpenseReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var report = await _premiumExpenseReport.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(report);
    }

    [HttpGet("reports/claims")]
    public async Task<IActionResult> GetClaimsReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var report = await _claimsReport.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(report);
    }

    [HttpGet("dashboard/expiry")]
    public async Task<IActionResult> GetExpiryDashboard(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var report = await _expiryReport.GetDashboardAsync(
            tenantId,
            companyId,
            accountingBookId,
            DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);

        return Ok(report);
    }

    [HttpGet("policies/{policyId:guid}/renewal-history")]
    public async Task<IActionResult> GetRenewalHistory(
    Guid policyId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _renewalHistoryReport.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            policyId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("notification-settings")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> GetNotificationSettings(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var settings = await _notificationSettingsService.GetAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return Ok(settings);
    }

    [HttpPut("notification-settings")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> UpdateNotificationSettings(
        UpdateInsuranceNotificationSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _notificationSettingsService.UpdateAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("renewal-reminders/run")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> RunRenewalReminders(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var count = await _renewalReminderService.SendRenewalRemindersAsync(
            tenantId,
            companyId,
            accountingBookId,
            DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);

        return Ok(new
        {
            CreatedNotifications = count
        });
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
}

public sealed record CreateInsurancePolicyRequest(
    Guid AccountingBookId,
    string PolicyNumber,
    string InsurerName,
    string? InsurerContact,
    InsuranceCoverageType CoverageType,
    DateOnly PolicyStartDate,
    DateOnly PolicyEndDate,
    decimal CoverageAmount,
    decimal PremiumAmount,
    string CurrencyCode,
    string? Description);

public sealed record RenewInsurancePolicyRequest(
    Guid AccountingBookId,
    string NewPolicyNumber,
    DateOnly NewStartDate,
    DateOnly NewEndDate,
    decimal NewCoverageAmount,
    decimal NewPremiumAmount,
    string? NewInsurerName,
    string? NewInsurerContact,
    string? NewDescription);

public sealed record AddInsuranceCoverageRequest(
    Guid AccountingBookId,
    Guid FixedAssetId,
    decimal InsuredValue);

public sealed record UpdateInsuranceCoverageRequest(
    Guid AccountingBookId,
    decimal InsuredValue);

public sealed record CreateInsuranceClaimRequest(
    Guid AccountingBookId,
    Guid FixedAssetId,
    string ClaimNumber,
    DateOnly IncidentDate,
    DateOnly ClaimDate,
    string IncidentDescription,
    decimal ClaimedAmount);

public sealed record ApproveInsuranceClaimRequest(
    Guid AccountingBookId,
    decimal ApprovedAmount,
    string? ResolutionNotes);

public sealed record RejectInsuranceClaimRequest(
    Guid AccountingBookId,
    string? ResolutionNotes);

public sealed record SettleInsuranceClaimRequest(
    Guid AccountingBookId,
    Guid BankAccountId,
    decimal SettledAmount);

public sealed record RecordInsurancePremiumPaymentRequest(
    Guid AccountingBookId,
    Guid BankAccountId,
    DateOnly PaymentDate,
    decimal Amount,
    string CurrencyCode,
    string? PaymentReference,
    string? Notes);

public sealed record ConfigureInsuranceSettingsRequest(
    Guid AccountingBookId,
    Guid? InsuranceRecoveryAccountId,
    Guid? InsuranceReceivableAccountId,
    Guid? InsurancePremiumExpenseAccountId);