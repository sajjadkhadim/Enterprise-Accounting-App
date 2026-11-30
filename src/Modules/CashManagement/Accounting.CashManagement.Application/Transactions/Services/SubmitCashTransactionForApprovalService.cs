
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.Domain.ChartOfAccounts.Enums;
using Accounting.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Application.Journals.Services;
using Accounting.GeneralLedger.Domain.Common.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.Entities;
using Accounting.GeneralLedger.Domain.Journals.Enums;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;
using Accounting.GeneralLedger.Domain.Journals.ValueObjects;

namespace Accounting.CashManagement.Application.Transactions.Services;

public sealed class SubmitCashTransactionForApprovalService
{
    private readonly ICashTransactionRepository _transactionRepository;
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly IJournalNumberGenerator _journalNumberGenerator;
    private readonly IJournalAccountValidator _accountValidator;
    private readonly CreateJournalEntryService _createJournalService;
    private readonly SubmitJournalForApprovalService _submitJournalService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitCashTransactionForApprovalService(
        ICashTransactionRepository transactionRepository,
        IBankAccountRepository bankAccountRepository,
        IJournalNumberGenerator journalNumberGenerator,
        IJournalAccountValidator accountValidator,
        CreateJournalEntryService createJournalService,
        SubmitJournalForApprovalService submitJournalService,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _bankAccountRepository = bankAccountRepository;
        _journalNumberGenerator = journalNumberGenerator;
        _accountValidator = accountValidator;
        _createJournalService = createJournalService;
        _submitJournalService = submitJournalService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CashTransactionResponse> ExecuteAsync(
        Guid transactionId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (transactionId == Guid.Empty)
            throw new ArgumentException("Cash transaction ID is required.");

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transaction = await _transactionRepository.GetForUpdateAsync(
                    transactionId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (transaction is null)
                    throw new KeyNotFoundException(
                        "Cash transaction was not found.");

                if (transaction.Status != CashTransactionStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft cash transactions can be submitted for approval.");

                var bankAccount = await _bankAccountRepository.GetForUpdateAsync(
                    transaction.BankAccountId,
                    tenantId!.Value,
                    companyId!.Value,
                    ct);

                if (bankAccount is null)
                    throw new InvalidOperationException(
                        "The associated bank account was not found.");

                if (bankAccount.Status != BankAccountStatus.Active)
                    throw new InvalidOperationException(
                        "The associated bank account is not active.");

                if (bankAccount.AccountingBookId != transaction.AccountingBookId)
                    throw new InvalidOperationException(
                        "The bank account does not belong to the transaction accounting book.");

                if (bankAccount.CurrencyCode != transaction.CurrencyCode)
                    throw new InvalidOperationException(
                        "The bank account currency does not match the transaction currency.");

                var bankGlAccountIsValid =
                    await _bankAccountRepository.GeneralLedgerAccountIsValidAsync(
                        tenantId!.Value,
                        transaction.AccountingBookId,
                        bankAccount.GeneralLedgerAccountId,
                        ct);

                if (!bankGlAccountIsValid)
                    throw new InvalidOperationException(
                        "The bank account GL account must be active, posting-enabled, and marked as a cash or cash equivalent account.");

                var counterAccountCategory =
                    await _accountValidator.GetPostingAccountCashFlowCategoryAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        transaction.AccountingBookId,
                        transaction.CounterAccountId,
                        ct);

                if (counterAccountCategory is null)
                    throw new InvalidOperationException(
                        "The counter account is not a valid posting account for this company and accounting book.");

                var bankAccountCategory =
                    await _accountValidator.GetPostingAccountCashFlowCategoryAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        transaction.AccountingBookId,
                        bankAccount.GeneralLedgerAccountId,
                        ct);

                if (bankAccountCategory is null)
                    throw new InvalidOperationException(
                        "The bank GL account is not a valid posting account.");

                var journalNumber =
                    await _journalNumberGenerator.GenerateNextAsync(
                        tenantId!.Value,
                        transaction.AccountingBookId,
                        transaction.TransactionDate,
                        ct);

                var journalType = transaction.TransactionType switch
                {
                    CashTransactionType.Deposit => JournalType.CashReceipt,
                    CashTransactionType.Withdrawal => JournalType.CashPayment,
                    _ => throw new InvalidOperationException(
                        "Unsupported cash transaction type.")
                };

                var journal = new JournalEntry(
                    tenantId!.Value,
                    transaction.CompanyId,
                    transaction.AccountingBookId,
                    journalNumber,
                    $"Cash transaction {transaction.TransactionNumber}: {transaction.Description}",
                    transaction.TransactionDate,
                    journalType,
                    JournalSource.CashManagement);

                var bankCashFlow = MapCashFlowActivity(bankAccountCategory.Value);
                var counterCashFlow = MapCashFlowActivity(counterAccountCategory.Value);

                var amount = new Money(
                    transaction.Amount,
                    transaction.CurrencyCode);

                var zero = new Money(
                    0,
                    transaction.CurrencyCode);

                if (transaction.TransactionType == CashTransactionType.Deposit)
                {
                    journal.AddLine(
                        bankAccount.GeneralLedgerAccountId,
                        $"Deposit - {bankAccount.AccountName}",
                        amount,
                        zero,
                        bankCashFlow);

                    journal.AddLine(
                        transaction.CounterAccountId,
                        transaction.Description,
                        zero,
                        amount,
                        counterCashFlow);
                }
                else
                {
                    journal.AddLine(
                        transaction.CounterAccountId,
                        transaction.Description,
                        amount,
                        zero,
                        counterCashFlow);

                    journal.AddLine(
                        bankAccount.GeneralLedgerAccountId,
                        $"Withdrawal - {bankAccount.AccountName}",
                        zero,
                        amount,
                        bankCashFlow);
                }

                if (!journal.IsBalanced())
                    throw new InvalidOperationException(
                        "The generated cash transaction journal is not balanced.");

                await _createJournalService.ExecuteWithinTransactionAsync(
                    journal,
                    tenantId!.Value,
                    userId,
                    ct);

                await _submitJournalService.ExecuteWithinTransactionAsync(
                    journal.Id,
                    tenantId!.Value,
                    userId,
                    ct);

                transaction.MarkAsPendingApproval(journal.Id);

                await _transactionRepository.SaveChangesAsync(ct);

                return new CashTransactionResponse(
                    transaction.Id,
                    transaction.CompanyId,
                    transaction.AccountingBookId,
                    transaction.BankAccountId,
                    transaction.CounterAccountId,
                    transaction.TransactionNumber,
                    transaction.Reference,
                    transaction.Description,
                    transaction.TransactionDate,
                    transaction.TransactionType,
                    transaction.Status,
                    transaction.Amount,
                    transaction.CurrencyCode,
                    transaction.JournalEntryId,
                    transaction.ReversalJournalEntryId,
                    transaction.CreatedAtUtc);
            },
            cancellationToken);
    }

    private static CashFlowActivity MapCashFlowActivity(
        CashFlowCategory category)
    {
        return category switch
        {
            CashFlowCategory.Operating => CashFlowActivity.Operating,
            CashFlowCategory.Investing => CashFlowActivity.Investing,
            CashFlowCategory.Financing => CashFlowActivity.Financing,
            CashFlowCategory.Excluded => CashFlowActivity.Excluded,
            _ => throw new ArgumentOutOfRangeException(
                nameof(category),
                "Invalid cash flow category.")
        };
    }
}
