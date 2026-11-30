
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementListService
{
    private readonly IBankStatementRepository _statementRepository;

    public BankStatementListService(
        IBankStatementRepository statementRepository)
    {
        _statementRepository = statementRepository;
    }

    public async Task<IReadOnlyList<BankStatementResponse>> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.", nameof(tenantId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.", nameof(companyId));

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.", nameof(accountingBookId));

        var statements = await _statementRepository.SearchAsync(
            tenantId,
            companyId,
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return statements.Select(statement => new BankStatementResponse(
            statement.Id,
            statement.CompanyId,
            statement.AccountingBookId,
            statement.BankAccountId,
            statement.StatementNumber,
            statement.StatementDate,
            statement.PeriodStartDate,
            statement.PeriodEndDate,
            statement.OpeningBalance,
            statement.ClosingBalance,
            statement.CurrencyCode,
            statement.Status,
            statement.SourceFileName,
            statement.Notes,
            statement.Lines.Count,
            statement.Lines.Count(x =>
                x.Status == Domain.Statements.Enums.BankStatementLineStatus.Matched ||
                x.Status == Domain.Statements.Enums.BankStatementLineStatus.Reconciled),
            statement.Lines.Count(x =>
                x.Status == Domain.Statements.Enums.BankStatementLineStatus.Unmatched),
            statement.CreatedAtUtc
        )).ToList();
    }
}
