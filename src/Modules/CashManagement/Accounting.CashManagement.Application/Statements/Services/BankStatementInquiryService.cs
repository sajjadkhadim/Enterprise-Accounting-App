
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementInquiryService
{
    private readonly IBankStatementRepository _statementRepository;

    public BankStatementInquiryService(
        IBankStatementRepository statementRepository)
    {
        _statementRepository = statementRepository;
    }

    public async Task<BankStatementResponse> ExecuteAsync(
        Guid statementId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Statement ID is required.", nameof(statementId));

        var statement = await _statementRepository.GetByIdAsync(
            statementId,
            tenantId,
            companyId,
            cancellationToken);

        if (statement is null)
            throw new KeyNotFoundException("Bank statement was not found.");

        return MapResponse(statement);
    }

    private static BankStatementResponse MapResponse(BankStatement statement)
    {
        return new BankStatementResponse(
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
            statement.CreatedAtUtc);
    }
}
