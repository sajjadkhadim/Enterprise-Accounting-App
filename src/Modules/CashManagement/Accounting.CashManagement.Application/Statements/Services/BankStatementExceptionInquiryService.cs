using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class BankStatementExceptionInquiryService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankStatementExceptionInquiryService(
        IBankStatementRepository statementRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _statementRepository = statementRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankStatementExceptionResponse>> ExecuteAsync(
        Guid accountingBookId,
        Guid? bankAccountId = null,
        DateOnly? periodStartDate = null,
        DateOnly? periodEndDate = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException(
                "Tenant and company contexts are required.");

        if (periodStartDate.HasValue &&
            periodEndDate.HasValue &&
            periodStartDate.Value > periodEndDate.Value)
        {
            throw new ArgumentException(
                "Period start date cannot be after period end date.");
        }

        var lines = await _statementRepository.GetExceptionsAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return lines.Select(line => new BankStatementExceptionResponse(
            line.Id,
            line.BankStatementId,
            line.LineNumber,
            line.TransactionDate,
            line.Description,
            line.Reference,
            line.Debit,
            line.Credit,
            line.CurrencyCode,
            line.IgnoreReason!,
            line.ResolvedByUserId!.Value,
            line.ResolvedAtUtc!.Value
        )).ToList();
    }
}