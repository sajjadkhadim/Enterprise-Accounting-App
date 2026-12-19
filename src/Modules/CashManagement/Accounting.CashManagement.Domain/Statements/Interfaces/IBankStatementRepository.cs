
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Models;
using Accounting.CashManagement.Domain.Transactions.Entities;
using Accounting.CashManagement.Domain.Transfers.Entities;

namespace Accounting.CashManagement.Domain.Statements.Interfaces;

public interface IBankStatementRepository
{
    Task<BankStatement?> GetByIdAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<BankStatement?> GetForUpdateAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default);

    Task<SupplierPaymentMatchData?> GetSupplierPaymentForMatchingAsync(
        Guid paymentId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SupplierPaymentMatchData>> GetSupplierPaymentCandidatesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNumberAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string statementNumber,
        CancellationToken cancellationToken = default);

    Task<bool> BankAccountIsValidAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatement>> SearchAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default);

    Task<CashTransaction?> GetCashTransactionForMatchingAsync(
        Guid transactionId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task<BankTransfer?> GetBankTransferForMatchingAsync(
        Guid transferId,
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CashTransaction>> GetCashTransactionCandidatesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankTransfer>> GetBankTransferCandidatesAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        string currencyCode,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatement>> GetForReconciliationReportAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BankStatementLine>> GetExceptionsAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasOverlappingStatementPeriodAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid bankAccountId,
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        Guid? excludeStatementId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasUnreconciledLinesAsync(
        Guid tenantId,
        Guid companyId,
        Guid bankAccountId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BankStatement statement,
        CancellationToken cancellationToken = default);

    Task AddLineAsync(
        BankStatementLine line,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
