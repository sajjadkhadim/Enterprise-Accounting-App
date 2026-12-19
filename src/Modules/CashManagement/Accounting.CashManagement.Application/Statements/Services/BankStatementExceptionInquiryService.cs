using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.CashManagement.Domain.Statements.Models;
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

    var tenantId = _tenantContext.TenantId!.Value;
    var companyId = _companyContext.CompanyId!.Value;

    var lines = await _statementRepository.GetExceptionsAsync(
        tenantId,
        companyId,
        accountingBookId,
        bankAccountId,
        periodStartDate,
        periodEndDate,
        cancellationToken);

    var statements = await _statementRepository.SearchAsync(
        tenantId,
        companyId,
        accountingBookId,
        bankAccountId,
        periodStartDate,
        periodEndDate,
        cancellationToken);

    var statementLookup = statements.ToDictionary(x => x.Id);

    var candidateCache = new Dictionary<Guid, IReadOnlyList<SupplierPaymentMatchData>>();

    var results = new List<BankStatementExceptionResponse>();

    foreach (var line in lines)
    {
        var response = new BankStatementExceptionResponse(
            line.Id,
            line.BankStatementId,
            line.LineNumber,
            line.TransactionDate,
            line.Description,
            line.Reference,
            line.Debit,
            line.Credit,
            line.CurrencyCode,
            line.IgnoreReason,
            line.ResolvedByUserId,
            line.ResolvedAtUtc,
            line.SupplierPaymentId);

        var potentialMatch = false;

        if (line.Credit > 0 &&
            !line.SupplierPaymentId.HasValue &&
            line.Status == Domain.Statements.Enums.BankStatementLineStatus.Unmatched &&
            statementLookup.TryGetValue(
                line.BankStatementId,
                out var statement))
        {
            if (!candidateCache.TryGetValue(
                    statement.BankAccountId,
                    out var candidates))
            {
                candidates =
                    await _statementRepository.GetSupplierPaymentCandidatesAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        statement.BankAccountId,
                        line.CurrencyCode,
                        statement.PeriodStartDate,
                        statement.PeriodEndDate,
                        cancellationToken);

                candidateCache[statement.BankAccountId] = candidates;
            }

            potentialMatch = candidates.Any(payment =>
                payment.Amount == line.Credit &&
                payment.CurrencyCode == line.CurrencyCode &&
                payment.PaymentDate == line.TransactionDate);
        }

        results.Add(response with
        {
            PotentialSupplierPayment = potentialMatch
        });
    }

    return results;
}
}