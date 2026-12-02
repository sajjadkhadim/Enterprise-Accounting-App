
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Accounting.CashManagement.Domain.BankAccounts.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Interfaces;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;
using Accounting.CashManagement.Domain.BankAccounts.Entities;
using Accounting.GeneralLedger.Domain.Journals.Interfaces;

namespace Accounting.CashManagement.Application.BankAccounts.Services;

public sealed class ChangeBankAccountStatusService
{
    private readonly IBankAccountRepository _repository;
    private readonly IBankAccountStatusAuditLogRepository _auditRepository;
    private readonly ICashTransactionRepository _transactionRepository;
    private readonly IBankTransferRepository _transferRepository;
    private readonly IBankStatementRepository _statementRepository;
    private readonly IJournalEntryRepository _journalEntryRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeBankAccountStatusService(
        IBankAccountRepository repository,
        IBankAccountStatusAuditLogRepository auditRepository,
        ICashTransactionRepository transactionRepository,
        IBankTransferRepository transferRepository,
        IBankStatementRepository statementRepository,
        IJournalEntryRepository journalEntryRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _auditRepository = auditRepository;
        _transactionRepository = transactionRepository;
        _transferRepository = transferRepository;
        _statementRepository = statementRepository;
        _journalEntryRepository = journalEntryRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(
        Guid bankAccountId,
        BankAccountStatus status,
        Guid performedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId == Guid.Empty)
            throw new ArgumentException("Bank account ID is required.");

        if (performedByUserId == Guid.Empty)
            throw new ArgumentException("Performed by user ID is required.");

        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid bank account status.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var bankAccount = await _repository.GetForUpdateAsync(
                    bankAccountId,
                    tenantId.Value,
                    companyId.Value,
                    ct);

                if (bankAccount is null)
                    throw new KeyNotFoundException("Bank account was not found.");

                var previousStatus = bankAccount.Status;

                if (previousStatus == status)
                    return true;

                if (status == BankAccountStatus.Closed)
                {
                    var hasOutstandingTransactions =
                        await _transactionRepository.HasOutstandingTransactionsAsync(
                            tenantId.Value,
                            companyId.Value,
                            bankAccountId,
                            ct);

                    if (hasOutstandingTransactions)
                        throw new InvalidOperationException(
                            "The bank account cannot be closed because outstanding cash transactions exist.");

                    var hasOutstandingTransfers =
                        await _transferRepository.HasOutstandingTransfersAsync(
                            tenantId.Value,
                            companyId.Value,
                            bankAccountId,
                            ct);

                    if (hasOutstandingTransfers)
                        throw new InvalidOperationException(
                            "The bank account cannot be closed because outstanding bank transfers exist.");

                    var hasUnreconciledLines =
                        await _statementRepository.HasUnreconciledLinesAsync(
                            tenantId.Value,
                            companyId.Value,
                            bankAccountId,
                            ct);

                    if (hasUnreconciledLines)
                        throw new InvalidOperationException(
                            "The bank account cannot be closed because unreconciled bank statement lines exist.");

                    // Calculate the current ledger balance.
                    var asOfDate = DateOnly.FromDateTime(DateTime.UtcNow);

                    var fromDate =
                        bankAccount.OpeningDate.HasValue &&
                        bankAccount.OpeningDate.Value <= asOfDate
                            ? bankAccount.OpeningDate.Value
                            : DateOnly.MinValue;

                    var journals =
                        await _journalEntryRepository.GetCashFlowJournalsAsync(
                            tenantId.Value,
                            companyId.Value,
                            bankAccount.AccountingBookId,
                            fromDate,
                            asOfDate,
                            ct);

                    var accountMovements = journals
                        .Where(j =>
                            !bankAccount.OpeningDate.HasValue ||
                            j.JournalDate >= bankAccount.OpeningDate.Value)
                        .SelectMany(j => j.Lines)
                        .Where(line =>
                            line.AccountId == bankAccount.GeneralLedgerAccountId)
                        .ToList();

                    // Do not silently ignore movements posted in another currency.
                    var mismatchedCurrency = accountMovements
                        .FirstOrDefault(line =>
                            !string.Equals(
                                line.Debit.CurrencyCode,
                                bankAccount.CurrencyCode,
                                StringComparison.OrdinalIgnoreCase));

                    if (mismatchedCurrency is not null)
                        throw new InvalidOperationException(
                            $"The bank account cannot be closed because its linked general ledger account contains journal movements in a different currency. Expected {bankAccount.CurrencyCode}, but found {mismatchedCurrency.Debit.CurrencyCode}.");

                    var totalDebits = accountMovements.Sum(
                        line => line.Debit.Amount);

                    var totalCredits = accountMovements.Sum(
                        line => line.Credit.Amount);

                    var openingBalance =
                        bankAccount.OpeningDate.HasValue &&
                        bankAccount.OpeningDate.Value <= asOfDate
                            ? bankAccount.OpeningBalance
                            : 0m;

                    var currentBalance =
                        openingBalance + totalDebits - totalCredits;

                    if (currentBalance != 0m)
                        throw new InvalidOperationException(
                            $"The bank account cannot be closed because its remaining balance is {currentBalance:N2} {bankAccount.CurrencyCode}. Transfer or otherwise settle the balance before closing it.");
                }

                bankAccount.ChangeStatus(status);

                var auditLog = new BankAccountStatusAuditLog(
                    tenantId.Value,
                    companyId.Value,
                    bankAccount.AccountingBookId,
                    bankAccount.Id,
                    bankAccount.AccountName,
                    (int)previousStatus,
                    (int)status,
                    performedByUserId);

                await _auditRepository.AddAsync(auditLog, ct);

                await _repository.SaveChangesAsync(ct);
                await _auditRepository.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken);
    }
}
