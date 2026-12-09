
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

public sealed class RecordInsurancePremiumPaymentService
{
    private readonly IFixedAssetInsurancePolicyRepository _policyRepository;
    private readonly IFixedAssetInsurancePremiumPaymentRepository _paymentRepository;
    private readonly IFixedAssetInsuranceSettingsRepository _settingsRepository;
    private readonly IFixedAssetInsuranceAuditLogRepository _auditRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ApproveJournalEntryService _approveJournalService;
    private readonly PostJournalEntryService _postJournalService;
    private readonly IUnitOfWork _unitOfWork;

    public RecordInsurancePremiumPaymentService(
        IFixedAssetInsurancePolicyRepository policyRepository,
        IFixedAssetInsurancePremiumPaymentRepository paymentRepository,
        IFixedAssetInsuranceSettingsRepository settingsRepository,
        IFixedAssetInsuranceAuditLogRepository auditRepository,
        IJournalNumberGenerator journalNumberGenerator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        ApproveJournalEntryService approveJournalService,
        PostJournalEntryService postJournalService,
        IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _paymentRepository = paymentRepository;
        _settingsRepository = settingsRepository;
        _auditRepository = auditRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _postJournalService = postJournalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid policyId,
        Guid userId,
        Guid bankAccountId,
        DateOnly paymentDate,
        decimal amount,
        string currencyCode,
        string? paymentReference = null,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            accountingBookId == Guid.Empty ||
            policyId == Guid.Empty ||
            userId == Guid.Empty ||
            bankAccountId == Guid.Empty)
        {
            throw new ArgumentException(
                "Tenant, company, accounting book, policy, user and bank account IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var policy = await _policyRepository.GetForUpdateAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    policyId,
                    ct);

                if (policy is null)
                    throw new InvalidOperationException(
                        "Insurance policy was not found.");

                if (policy.Status != InsurancePolicyStatus.Active)
                    throw new InvalidOperationException(
                        "Premium payments can only be recorded for active policies.");

                var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

                if (normalizedCurrency != policy.CurrencyCode)
                    throw new InvalidOperationException(
                        "Payment currency must match the insurance policy currency.");

                if (paymentDate < policy.PolicyStartDate ||
                    paymentDate > policy.PolicyEndDate)
                    throw new InvalidOperationException(
                        "Payment date must fall within the policy period.");

                var settings = await _settingsRepository.GetByAccountingBookAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    ct);

                if (settings?.InsurancePremiumExpenseAccountId is null)
                    throw new InvalidOperationException(
                        "The insurance premium expense account must be configured.");

                var payment = new FixedAssetInsurancePremiumPayment(
                    tenantId,
                    companyId,
                    accountingBookId,
                    policyId,
                    paymentDate,
                    amount,
                    normalizedCurrency,
                    paymentReference,
                    notes);

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId,
                        accountingBookId,
                        paymentDate,
                        ct);

                var money = new Money(amount, normalizedCurrency);

                var journal = new JournalEntry(
                    tenantId,
                    companyId,
                    accountingBookId,
                    journalNumber,
                    $"Insurance premium payment - {policy.PolicyNumber}",
                    paymentDate,
                    JournalType.CashPayment,
                    JournalSource.FixedAssets);

                journal.AddLine(
                    settings.InsurancePremiumExpenseAccountId.Value,
                    $"Insurance premium expense - {policy.PolicyNumber}",
                    money,
                    Money.Zero(normalizedCurrency),
                    CashFlowActivity.Operating);

                journal.AddLine(
                    bankAccountId,
                    $"Insurance premium paid - {policy.PolicyNumber}",
                    Money.Zero(normalizedCurrency),
                    money,
                    CashFlowActivity.Operating);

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

                payment.AssociateJournalEntry(journal.Id);

                await _paymentRepository.AddAsync(payment, ct);

                await _auditRepository.AddAsync(
                    new FixedAssetInsuranceAuditLog(
                        tenantId,
                        companyId,
                        accountingBookId,
                        policyId,
                        null,
                        null,
                        InsuranceAuditAction.PremiumPaymentRecorded,
                        null,
                        amount.ToString("0.00"),
                        $"Premium payment of {amount:0.00} {normalizedCurrency} recorded for policy {policy.PolicyNumber}. Journal: {journal.JournalNumber}.",
                        userId),
                    ct);

                await _paymentRepository.SaveChangesAsync(ct);

                return payment.Id;
            },
            cancellationToken);
    }
}
