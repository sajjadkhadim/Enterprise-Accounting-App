
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Enums;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Transactions.Enums;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class MatchBankStatementLineService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public MatchBankStatementLineService(
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<MatchBankStatementLineResponse> ExecuteAsync(
        Guid statementId,
        Guid lineId,
        MatchBankStatementLineRequest request,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.", nameof(statementId));

        if (lineId == Guid.Empty)
            throw new ArgumentException("Bank statement line ID is required.", nameof(lineId));

        ArgumentNullException.ThrowIfNull(request);

        var suppliedMatchCount =
            (request.CashTransactionId.HasValue ? 1 : 0) +
            (request.BankTransferId.HasValue ? 1 : 0) +
            (request.SupplierPaymentId.HasValue ? 1 : 0);

        if (suppliedMatchCount != 1)
        {
            throw new ArgumentException(
                "Provide exactly one cash transaction ID, bank transfer ID, or supplier payment ID.");
        }

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var tenantId = _tenantContext.TenantId!.Value;
            var companyId = _companyContext.CompanyId!.Value;

            var statement = await _statementRepository.GetForUpdateAsync(
                statementId,
                tenantId,
                companyId,
                ct);

            if (statement is null)
                throw new KeyNotFoundException("Bank statement was not found.");

            var line = statement.Lines.FirstOrDefault(x => x.Id == lineId);

            if (line is null)
                throw new KeyNotFoundException("Bank statement line was not found.");

            if (line.Status != BankStatementLineStatus.Unmatched)
                throw new InvalidOperationException(
                    "Only unmatched statement lines can be matched.");

            if (request.CashTransactionId.HasValue)
            {
                var transaction =
                    await _statementRepository.GetCashTransactionForMatchingAsync(
                        request.CashTransactionId.Value,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (transaction is null)
                    throw new InvalidOperationException(
                        "A posted cash transaction for this bank account was not found.");

                var expectedDebit =
                    transaction.TransactionType == CashTransactionType.Deposit
                        ? transaction.Amount
                        : 0m;

                var expectedCredit =
                    transaction.TransactionType == CashTransactionType.Withdrawal
                        ? transaction.Amount
                        : 0m;

                ValidateLine(
                    line.Debit,
                    line.Credit,
                    line.CurrencyCode,
                    line.TransactionDate,
                    expectedDebit,
                    expectedCredit,
                    transaction.CurrencyCode,
                    transaction.TransactionDate);

                line.MarkAsMatched(transaction.Id);
            }
            else if (request.SupplierPaymentId.HasValue)
            {
                var payment =
                    await _statementRepository.GetSupplierPaymentForMatchingAsync(
                        request.SupplierPaymentId.Value,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (payment is null)
                    throw new InvalidOperationException(
                        "A posted supplier payment for this bank account was not found.");

                ValidateLine(
                    line.Debit,
                    line.Credit,
                    line.CurrencyCode,
                    line.TransactionDate,
                    0m,
                    payment.Amount,
                    payment.CurrencyCode,
                    payment.PaymentDate);

                line.MarkAsMatchedSupplierPayment(payment.Id);
            }
            else
            {
                var transfer =
                    await _statementRepository.GetBankTransferForMatchingAsync(
                        request.BankTransferId!.Value,
                        tenantId,
                        companyId,
                        statement.AccountingBookId,
                        statement.BankAccountId,
                        ct);

                if (transfer is null)
                    throw new InvalidOperationException(
                        "A posted bank transfer involving this bank account was not found.");

                var isIncoming =
                    transfer.DestinationBankAccountId == statement.BankAccountId;

                var expectedDebit = isIncoming ? transfer.Amount : 0m;
                var expectedCredit = isIncoming ? 0m : transfer.Amount;

                ValidateLine(
                    line.Debit,
                    line.Credit,
                    line.CurrencyCode,
                    line.TransactionDate,
                    expectedDebit,
                    expectedCredit,
                    transfer.CurrencyCode,
                    transfer.TransferDate);

                line.MarkAsMatchedBankTransfer(transfer.Id);
            }

            await _statementRepository.SaveChangesAsync(ct);

            return new MatchBankStatementLineResponse(
                line.Id,
                line.BankStatementId,
                line.LineNumber,
                line.Status,
                line.CashTransactionId,
                line.BankTransferId,
                line.SupplierPaymentId);
        }, cancellationToken);
    }

    private static void ValidateLine(
        decimal actualDebit,
        decimal actualCredit,
        string actualCurrency,
        DateOnly actualDate,
        decimal expectedDebit,
        decimal expectedCredit,
        string expectedCurrency,
        DateOnly expectedDate)
    {
        if (actualDebit != expectedDebit ||
            actualCredit != expectedCredit)
        {
            throw new InvalidOperationException(
                "The statement line debit/credit amounts do not match the transaction.");
        }

        if (!string.Equals(
                actualCurrency.Trim(),
                expectedCurrency.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The statement line currency does not match the transaction currency.");
        }

        if (actualDate != expectedDate)
        {
            throw new InvalidOperationException(
                "The statement line transaction date does not match the transaction date.");
        }
    }
}
