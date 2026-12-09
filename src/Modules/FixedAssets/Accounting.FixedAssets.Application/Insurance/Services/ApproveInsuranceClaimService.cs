
using Accounting.Application.Abstractions;
using Accounting.FixedAssets.Domain.Insurance.Entities;
using Accounting.FixedAssets.Domain.Insurance.Enums;
using Accounting.FixedAssets.Domain.Insurance.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.FixedAssets.Application.Insurance.Services;

public sealed class ApproveInsuranceClaimService
{
    private readonly IFixedAssetInsuranceClaimRepository _claimRepository;
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsuranceSettingsRepository _settingsRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public ApproveInsuranceClaimService(
        IFixedAssetInsuranceClaimRepository claimRepository,
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsuranceSettingsRepository settingsRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService,
        IUnitOfWork unitOfWork)
    {
        _claimRepository = claimRepository;
        _policyRepository = policyRepository;
        _settingsRepository = settingsRepository;
        _auditRepository = auditRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid claimId,
        Guid userId,
        decimal approvedAmount,
        string? resolutionNotes = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            claimId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, claim and user IDs are required.");
        }

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var claim = await _claimRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    claimId,
                    ct);

                if (claim is null)
                    throw new InvalidOperationException(
                        "Insurance claim was not found.");

                if (claim.ApprovalJournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "An approval journal already exists for this claim.");

                var policy = await _policyRepository.GetByIdAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    claim.InsurancePolicyId,
                    ct);

                if (policy is null)
                    throw new InvalidOperationException(
                        "The insurance policy associated with this claim was not found.");

                var settings = await _settingsRepository.GetByAccountingBookAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    ct);

                if (settings is null ||
                    !settings.InsuranceReceivableAccountId.HasValue ||
                    !settings.InsuranceRecoveryAccountId.HasValue)
                {
                    throw new InvalidOperationException(
                        "Insurance receivable and recovery income accounts must be configured before approving claims.");
                }

                var previousStatus = claim.Status.ToString();

                claim.Approve(approvedAmount);

                var journalDate = DateOnly.FromDateTime(DateTime.UtcNow);

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        accountingBookId,
                        journalDate,
                        ct);

                var amount = new Money(
                    claim.ApprovedAmount ?? 0m,
                    policy.CurrencyCode);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Insurance claim {claim.ClaimNumber} approval",
                    journalDate,
                    JournalType.General,
                    JournalSource.FixedAssets);

                journal.AddLine(
                    settings.InsuranceReceivableAccountId.Value,
                    $"Insurance receivable - claim {claim.ClaimNumber}",
                    amount,
                    Money.Zero(policy.CurrencyCode),
                    CashFlowActivity.Excluded);

                journal.AddLine(
                    settings.InsuranceRecoveryAccountId.Value,
                    $"Insurance recovery income - claim {claim.ClaimNumber}",
                    Money.Zero(policy.CurrencyCode),
                    amount,
                    CashFlowActivity.Excluded);

                await _createJournalService.ExecuteWithinTransactionAsync(
                    journal,
                    tenantId,
                    userId,
                    ct);

                await _submitJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                await _approveJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                await _postJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId,
                    userId,
                    ct);

                claim.AssociateApprovalJournalEntry(journal.Id);

                var action = claim.Status == InsuranceClaimStatus.Approved
                    ? InsuranceAuditAction.ClaimApproved
                    : InsuranceAuditAction.ClaimPartiallyApproved;

                var description =
                    $"Insurance claim {claim.ClaimNumber} approved for {claim.ApprovedAmount:0.00} {policy.CurrencyCode}. " +
                    $"Journal: {journal.JournalNumber}.";

                if (!string.IsNullOrWhiteSpace(resolutionNotes))
                    description += $" Resolution: {resolutionNotes.Trim()}";

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        claim.InsurancePolicyId,
                        null,
                        claim.Id,
                        action,
                        previousStatus,
                        claim.Status.ToString(),
                        description,
                        userId),
                    ct);

                await _claimRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}
