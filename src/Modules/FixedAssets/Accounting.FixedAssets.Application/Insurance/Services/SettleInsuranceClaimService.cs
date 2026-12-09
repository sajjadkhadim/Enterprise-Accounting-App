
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

public sealed class SettleInsuranceClaimService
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

    public SettleInsuranceClaimService(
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
        Guid bankAccountId,
        decimal settledAmount,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            claimId == Guid.Empty ||
            userId == Guid.Empty ||
            bankAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, claim, user and bank account IDs are required.");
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

                if (!claim.ApprovalJournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "The insurance claim must have a posted approval journal before settlement.");

                if (claim.SettlementJournalEntryId.HasValue)
                    throw new InvalidOperationException(
                        "A settlement journal already exists for this claim.");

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

                if (settings?.InsuranceReceivableAccountId is null)
                    throw new InvalidOperationException(
                        "The insurance receivable account must be configured.");

                var previousStatus = claim.Status.ToString();

                claim.Settle(settledAmount);

                var journalDate = DateOnly.FromDateTime(DateTime.UtcNow);

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        accountingBookId,
                        journalDate,
                        ct);

                var amount = new Money(
                    settledAmount,
                    policy.CurrencyCode);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Insurance claim {claim.ClaimNumber} settlement",
                    journalDate,
                    JournalType.CashReceipt,
                    JournalSource.FixedAssets);

                journal.AddLine(
                    bankAccountId,
                    $"Insurance settlement received - {claim.ClaimNumber}",
                    amount,
                    Money.Zero(policy.CurrencyCode),
                    CashFlowActivity.Investing);

                journal.AddLine(
                    settings.InsuranceReceivableAccountId.Value,
                    $"Clear insurance receivable - {claim.ClaimNumber}",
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

                claim.AssociateSettlementJournalEntry(journal.Id);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        claim.InsurancePolicyId,
                        null,
                        claim.Id,
                        InsuranceAuditAction.ClaimSettled,
                        previousStatus,
                        claim.Status.ToString(),
                        $"Insurance claim {claim.ClaimNumber} settled for {settledAmount:0.00} {policy.CurrencyCode}. Journal: {journal.JournalNumber}.",
                        userId),
                    ct);

                await _claimRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}
