
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Domain.Statements.Entities;
using Accounting.CashManagement.Domain.Statements.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Statements.Services;

public sealed class AddBankStatementLineService
{
    private readonly IBankStatementRepository _statementRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public AddBankStatementLineService(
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

    public async Task<BankStatementLineResponse> ExecuteAsync(
        Guid statementId,
        AddBankStatementLineRequest request,
        CancellationToken cancellationToken = default)
    {
        if (statementId == Guid.Empty)
            throw new ArgumentException("Bank statement ID is required.", nameof(statementId));

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            throw new InvalidOperationException("Tenant and company contexts are required.");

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

            var line = new BankStatementLine(
                tenantId,
                statement.Id,
                request.LineNumber,
                request.TransactionDate,
                request.ValueDate,
                request.Description,
                request.Reference,
                request.Debit,
                request.Credit,
                request.CurrencyCode.Trim().ToUpperInvariant());

            statement.AddLine(line);
            await _statementRepository.AddLineAsync(line, ct);
            await _statementRepository.SaveChangesAsync(ct);

            return new BankStatementLineResponse(
                line.Id,
                line.BankStatementId,
                line.LineNumber,
                line.TransactionDate,
                line.ValueDate,
                line.Description,
                line.Reference,
                line.Debit,
                line.Credit,
                line.CurrencyCode,
                line.Status,
                line.CashTransactionId,
                line.BankTransferId,
                line.CreatedAtUtc);
        }, cancellationToken);
    }
}
