
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class CreateBankStatementService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBankStatementService(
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

    public async Task<BankStatementResponse> ExecuteAsync(
        Guid accountingBookId,
        CreateBankStatementRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (accountingBookId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book ID is required.",
                nameof(accountingBookId));

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || companyId is null)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var currencyCode = request.CurrencyCode?.Trim().ToUpperInvariant()
                    ?? string.Empty;

                var bankAccountIsValid =
                    await _statementRepository.BankAccountIsValidAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        accountingBookId,
                        request.BankAccountId,
                        currencyCode,
                        ct);

                if (!bankAccountIsValid)
                    throw new InvalidOperationException(
                        "The bank account is invalid, inactive, or has a different currency.");

                var numberExists =
                    await _statementRepository.ExistsByNumberAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        accountingBookId,
                        request.BankAccountId,
                        request.StatementNumber,
                        ct);

                if (numberExists)
                    throw new InvalidOperationException(
                        "A bank statement with this number already exists for the bank account.");

                var hasOverlappingPeriod =
                    await _statementRepository.HasOverlappingStatementPeriodAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        accountingBookId,
                        request.BankAccountId,
                        request.PeriodStartDate,
                        request.PeriodEndDate,
                        cancellationToken: ct);

                if (hasOverlappingPeriod)
                {
                    throw new InvalidOperationException(
                        "Another bank statement already exists for this bank account with an overlapping period.");
                }

                var statement = new BankStatement(
                    tenantId!.Value,
                    companyId!.Value,
                    accountingBookId,
                    request.BankAccountId,
                    request.StatementNumber,
                    request.StatementDate,
                    request.PeriodStartDate,
                    request.PeriodEndDate,
                    request.OpeningBalance,
                    request.ClosingBalance,
                    currencyCode,
                    request.SourceFileName,
                    request.Notes);

                await _statementRepository.AddAsync(statement, ct);
                await _statementRepository.SaveChangesAsync(ct);

                return MapResponse(statement);
            },
            cancellationToken);
    }

    private static BankStatementResponse MapResponse(
        BankStatement statement)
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
